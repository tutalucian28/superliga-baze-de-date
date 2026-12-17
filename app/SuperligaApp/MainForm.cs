using System.Data;
using Npgsql;

namespace SuperligaApp;

public partial class MainForm : Form
{
    // Valorile permise de constrangerea CHECK de pe coloana jucator.post
    private static readonly string[] Posturi = { "Portar", "Fundas", "Mijlocas", "Atacant" };

    // ID-ul jucatorului selectat in tabel (null = niciun jucator selectat)
    private int? idSelectat = null;

    // Cate randuri afiseaza fiecare tab (pentru bara de stare de jos)
    private int nrJucatori = 0;
    private int nrMeciuri = 0;

    public MainForm()
    {
        InitializeComponent();   // construieste fereastra (codul e in MainForm.Designer.cs)
        // iconita ferestrei = iconita aplicatiei (superliga.ico, setata in .csproj)
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        AplicaTema();            // culorile si designul ferestrei (codul e in MainForm.Tema.cs)
    }

    // Se executa o singura data, cand se deschide fereastra
    private void MainForm_Load(object sender, EventArgs e)
    {
        try
        {
            IncarcaListe();
            IncarcaJucatori();
            IncarcaListeMeciuri();     // tabul Meciuri (codul e in MainForm.Meciuri.cs)
            IncarcaMeciuri();
            IncarcaClasament();        // taburile Clasament si Marcatori (MainForm.Rapoarte.cs)
            IncarcaListeMarcatori();
            IncarcaMarcatori();
            AfiseazaNrRezultate();
            lblConexiune.Text = "Conectat la baza de date superliga (PostgreSQL)";
        }
        catch (Exception ex)
        {
            lblConexiune.Text = "Fara conexiune la baza de date";
            MessageBox.Show("Nu s-a putut face conexiunea la baza de date:\n\n" + ex.Message,
                            "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // La schimbarea tabului, bara de stare arata cate randuri are tabul curent
    // Clasamentul si marcatorii se recalculeaza la fiecare deschidere a tabului,
    // ca sa includa meciurile adaugate/modificate intre timp in tabul Meciuri
    private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (tabControl.SelectedTab == tabClasament) IncarcaClasament();
            else if (tabControl.SelectedTab == tabMarcatori) IncarcaMarcatori();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        AfiseazaNrRezultate();
    }

    private void AfiseazaNrRezultate()
    {
        if (tabControl.SelectedTab == tabJucatori)
            lblNrRezultate.Text = $"{nrJucatori} jucatori gasiti";
        else if (tabControl.SelectedTab == tabMeciuri)
            lblNrRezultate.Text = $"{nrMeciuri} meciuri gasite";
        else if (tabControl.SelectedTab == tabClasament)
            lblNrRezultate.Text = $"{nrClasament} echipe in clasament";
        else
            lblNrRezultate.Text = $"{nrMarcatori} marcatori";
    }

    // ------------------------------------------------------------------
    //  Functii ajutatoare pentru lucrul cu baza de date
    // ------------------------------------------------------------------

    // Ruleaza un SELECT si intoarce rezultatul ca tabel (DataTable)
    private static DataTable CitesteTabel(string sql, params NpgsqlParameter[] parametri)
    {
        using var conexiune = Db.Conectare();
        using var comanda = new NpgsqlCommand(sql, conexiune);
        comanda.Parameters.AddRange(parametri);
        using var adaptor = new NpgsqlDataAdapter(comanda);
        var tabel = new DataTable();
        adaptor.Fill(tabel);
        return tabel;
    }

    // Ruleaza un INSERT / UPDATE / DELETE; intoarce true daca a modificat cel putin un rand
    private static bool ExecutaComanda(string sql, NpgsqlParameter[] parametri)
    {
        try
        {
            using var conexiune = Db.Conectare();
            using var comanda = new NpgsqlCommand(sql, conexiune);
            comanda.Parameters.AddRange(parametri);
            int randuriAfectate = comanda.ExecuteNonQuery();   // ExecuteNonQuery = comenzi care nu intorc tabel
            if (randuriAfectate == 0)
            {
                Avertizare("Nicio linie nu a fost modificata (inregistrarea nu mai exista?).");
                return false;
            }
            return true;
        }
        catch (PostgresException ex)          // eroare trimisa de PostgreSQL (o constrangere incalcata etc.)
        {
            MessageBox.Show(MesajEroare(ex), "Operatie refuzata de baza de date",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
        catch (Exception ex)                   // alta eroare (de ex. conexiunea a cazut)
        {
            MessageBox.Show(ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }

    // Traduce codurile de eroare PostgreSQL in mesaje pe intelesul utilizatorului
    private static string MesajEroare(PostgresException ex)
    {
        switch (ex.SqlState)
        {
            case "23505":   // unique_violation -> UNIQUE (id_echipa, numar_tricou)
                return "Exista deja un jucator cu acest numar de tricou in echipa aleasa.";
            case "23514":   // check_violation
                return "Datele nu respecta o regula (CHECK) a bazei de date: " + ex.ConstraintName;
            case "23502":   // not_null_violation
                return "Lipseste o valoare obligatorie: " + ex.ColumnName;
            case "23503":   // foreign_key_violation
                return "Valoarea aleasa nu exista in tabelul legat (cheie externa): " + ex.ConstraintName;
            default:
                return ex.MessageText;
        }
    }

    private static void Avertizare(string mesaj)
    {
        MessageBox.Show(mesaj, "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private static void Informare(string mesaj)
    {
        MessageBox.Show(mesaj, "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // ------------------------------------------------------------------
    //  Tabul Jucatori: incarcarea datelor
    // ------------------------------------------------------------------

    // Umple listele derulante: echipele (din baza de date) si posturile
    private void IncarcaListe()
    {
        // lista de echipe pentru cautare: primul rand "(toate)" cu id 0
        DataTable echipeCautare = CitesteTabel("SELECT id_echipa, nume FROM echipa ORDER BY nume");
        DataRow toate = echipeCautare.NewRow();
        toate["id_echipa"] = 0;
        toate["nume"] = "(toate)";
        echipeCautare.Rows.InsertAt(toate, 0);

        cmbCautEchipa.DisplayMember = "nume";        // ce vede utilizatorul
        cmbCautEchipa.ValueMember = "id_echipa";     // ce folosim in SQL
        cmbCautEchipa.DataSource = echipeCautare;

        // lista de echipe pentru formular: primul rand "(fara echipa)" -> NULL in baza de date
        DataTable echipeFormular = echipeCautare.Copy();
        echipeFormular.Rows[0]["nume"] = "(fara echipa)";
        cmbEchipa.DisplayMember = "nume";
        cmbEchipa.ValueMember = "id_echipa";
        cmbEchipa.DataSource = echipeFormular;

        cmbCautPost.Items.Clear();
        cmbCautPost.Items.Add("(toate)");
        cmbCautPost.Items.AddRange(Posturi);
        cmbCautPost.SelectedIndex = 0;

        cmbPost.Items.Clear();
        cmbPost.Items.AddRange(Posturi);
        cmbPost.SelectedIndex = -1;
    }

    // Citeste jucatorii din baza de date, tinand cont de criteriile de cautare completate
    private void IncarcaJucatori()
    {
        string sql = @"SELECT j.id_jucator, j.nume, j.prenume, j.data_nasterii, j.nationalitate,
                              j.post, j.numar_tricou, e.nume AS echipa, j.id_echipa
                       FROM jucator j
                       LEFT JOIN echipa e ON j.id_echipa = e.id_echipa";

        // Cautare multi-criteriu: adaugam in WHERE doar criteriile completate
        var conditii = new List<string>();
        var parametri = new List<NpgsqlParameter>();

        string nume = txtCautNume.Text.Trim();
        if (nume != "")
        {
            conditii.Add("(j.nume ILIKE @nume OR j.prenume ILIKE @nume)");   // ILIKE = LIKE fara litere mari/mici
            parametri.Add(new NpgsqlParameter("nume", "%" + nume + "%"));
        }

        int idEchipa = Convert.ToInt32(cmbCautEchipa.SelectedValue);
        if (idEchipa != 0)
        {
            conditii.Add("j.id_echipa = @id_echipa");
            parametri.Add(new NpgsqlParameter("id_echipa", idEchipa));
        }

        if (cmbCautPost.SelectedIndex > 0)
        {
            conditii.Add("j.post = @post");
            parametri.Add(new NpgsqlParameter("post", cmbCautPost.SelectedItem.ToString()));
        }

        if (conditii.Count > 0)
            sql += " WHERE " + string.Join(" AND ", conditii);
        sql += " ORDER BY echipa NULLS LAST, j.nume, j.prenume";

        DataTable jucatori = CitesteTabel(sql, parametri.ToArray());
        dgvJucatori.DataSource = jucatori;
        FormateazaTabel();
        dgvJucatori.ClearSelection();
        nrJucatori = jucatori.Rows.Count;
        AfiseazaNrRezultate();
    }

    // Nume frumoase pentru coloane si ascunderea coloanei tehnice id_echipa
    private void FormateazaTabel()
    {
        dgvJucatori.Columns["id_jucator"].HeaderText = "ID";
        dgvJucatori.Columns["nume"].HeaderText = "Nume";
        dgvJucatori.Columns["prenume"].HeaderText = "Prenume";
        dgvJucatori.Columns["data_nasterii"].HeaderText = "Data nasterii";
        dgvJucatori.Columns["data_nasterii"].DefaultCellStyle.Format = "dd.MM.yyyy";
        dgvJucatori.Columns["nationalitate"].HeaderText = "Nationalitate";
        dgvJucatori.Columns["post"].HeaderText = "Post";
        dgvJucatori.Columns["numar_tricou"].HeaderText = "Tricou";
        dgvJucatori.Columns["echipa"].HeaderText = "Echipa";
        dgvJucatori.Columns["id_echipa"].Visible = false;

        dgvJucatori.Columns["id_jucator"].FillWeight = 40;
        dgvJucatori.Columns["numar_tricou"].FillWeight = 50;
    }

    // ------------------------------------------------------------------
    //  Tabul Jucatori: butoane si formular
    // ------------------------------------------------------------------

    private void btnCauta_Click(object sender, EventArgs e)
    {
        try { IncarcaJucatori(); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void btnReseteaza_Click(object sender, EventArgs e)
    {
        txtCautNume.Text = "";
        cmbCautEchipa.SelectedIndex = 0;
        cmbCautPost.SelectedIndex = 0;
        btnCauta_Click(sender, e);
    }

    // Click pe un rand din tabel -> datele jucatorului apar in formular
    private void dgvJucatori_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;   // click pe capul de tabel

        DataGridViewRow rand = dgvJucatori.Rows[e.RowIndex];
        idSelectat = Convert.ToInt32(rand.Cells["id_jucator"].Value);

        txtNume.Text = rand.Cells["nume"].Value.ToString();
        txtPrenume.Text = rand.Cells["prenume"].Value.ToString();
        dtpDataNasterii.Value = Convert.ToDateTime(rand.Cells["data_nasterii"].Value);
        txtNationalitate.Text = rand.Cells["nationalitate"].Value.ToString();   // NULL -> ""
        cmbPost.SelectedItem = rand.Cells["post"].Value.ToString();

        object tricou = rand.Cells["numar_tricou"].Value;
        txtTricou.Text = tricou == DBNull.Value ? "" : tricou.ToString();

        object echipa = rand.Cells["id_echipa"].Value;
        cmbEchipa.SelectedValue = echipa == DBNull.Value ? 0 : Convert.ToInt32(echipa);

        lblSelectat.Text = $"Jucator selectat: ID {idSelectat}";
    }

    // Verifica formularul si construieste parametrii pentru INSERT / UPDATE
    private bool CitesteFormular(out List<NpgsqlParameter> parametri)
    {
        parametri = null;

        string nume = txtNume.Text.Trim();
        string prenume = txtPrenume.Text.Trim();
        if (nume == "" || prenume == "")
        {
            Avertizare("Numele si prenumele sunt obligatorii.");
            return false;
        }
        if (cmbPost.SelectedIndex < 0)
        {
            Avertizare("Alege postul jucatorului.");
            return false;
        }

        // numarul de tricou poate lipsi (NULL); daca e completat trebuie sa fie intre 1 si 99
        object tricou = DBNull.Value;
        string textTricou = txtTricou.Text.Trim();
        if (textTricou != "")
        {
            if (!int.TryParse(textTricou, out int nr) || nr < 1 || nr > 99)
            {
                Avertizare("Numarul de tricou trebuie sa fie un numar intre 1 si 99.");
                return false;
            }
            tricou = nr;
        }

        string nationalitate = txtNationalitate.Text.Trim();
        int idEchipa = Convert.ToInt32(cmbEchipa.SelectedValue);

        parametri = new List<NpgsqlParameter>
        {
            new NpgsqlParameter("nume", nume),
            new NpgsqlParameter("prenume", prenume),
            new NpgsqlParameter("data_nasterii", DateOnly.FromDateTime(dtpDataNasterii.Value)),
            new NpgsqlParameter("nationalitate", nationalitate == "" ? "Romania" : nationalitate),
            new NpgsqlParameter("post", cmbPost.SelectedItem.ToString()),
            new NpgsqlParameter("numar_tricou", tricou),
            new NpgsqlParameter("id_echipa", idEchipa == 0 ? (object)DBNull.Value : idEchipa)
        };
        return true;
    }

    private void btnAdauga_Click(object sender, EventArgs e)
    {
        if (!CitesteFormular(out var parametri)) return;

        string sql = @"INSERT INTO jucator (nume, prenume, data_nasterii, nationalitate, post, numar_tricou, id_echipa)
                       VALUES (@nume, @prenume, @data_nasterii, @nationalitate, @post, @numar_tricou, @id_echipa)";

        if (ExecutaComanda(sql, parametri.ToArray()))
        {
            Informare("Jucatorul a fost adaugat.");
            GolesteFormular();
            btnCauta_Click(sender, e);
        }
    }

    private void btnModifica_Click(object sender, EventArgs e)
    {
        if (idSelectat == null)
        {
            Avertizare("Selecteaza mai intai un jucator din tabel.");
            return;
        }
        if (!CitesteFormular(out var parametri)) return;
        parametri.Add(new NpgsqlParameter("id_jucator", idSelectat.Value));

        string sql = @"UPDATE jucator
                       SET nume = @nume, prenume = @prenume, data_nasterii = @data_nasterii,
                           nationalitate = @nationalitate, post = @post,
                           numar_tricou = @numar_tricou, id_echipa = @id_echipa
                       WHERE id_jucator = @id_jucator";

        if (ExecutaComanda(sql, parametri.ToArray()))
        {
            Informare("Datele jucatorului au fost modificate.");
            GolesteFormular();
            btnCauta_Click(sender, e);
        }
    }

    private void btnSterge_Click(object sender, EventArgs e)
    {
        if (idSelectat == null)
        {
            Avertizare("Selecteaza mai intai un jucator din tabel.");
            return;
        }

        // confirmare inainte de stergere
        DialogResult raspuns = MessageBox.Show(
            $"Sigur stergi jucatorul {txtNume.Text} {txtPrenume.Text}?\n\n" +
            "Se vor sterge automat si participarile lui la meciuri (ON DELETE CASCADE).",
            "Confirmare stergere", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (raspuns != DialogResult.Yes) return;

        string sql = "DELETE FROM jucator WHERE id_jucator = @id_jucator";
        var parametri = new[] { new NpgsqlParameter("id_jucator", idSelectat.Value) };

        if (ExecutaComanda(sql, parametri))
        {
            Informare("Jucatorul a fost sters.");
            GolesteFormular();
            btnCauta_Click(sender, e);
        }
    }

    private void btnGoleste_Click(object sender, EventArgs e)
    {
        GolesteFormular();
    }

    private void GolesteFormular()
    {
        idSelectat = null;
        txtNume.Text = "";
        txtPrenume.Text = "";
        dtpDataNasterii.Value = new DateTime(2000, 1, 1);
        txtNationalitate.Text = "Romania";
        cmbPost.SelectedIndex = -1;
        txtTricou.Text = "";
        cmbEchipa.SelectedIndex = 0;
        lblSelectat.Text = "Niciun jucator selectat (completeaza si apasa Adauga)";
        dgvJucatori.ClearSelection();
    }
}
