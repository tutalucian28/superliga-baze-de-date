using System.Data;
using Npgsql;
using NpgsqlTypes;

namespace SuperligaApp;

// Aceeasi clasa MainForm (partial = clasa e impartita in mai multe fisiere).
// Aici e doar codul pentru tabul "Meciuri".
public partial class MainForm
{
    // ID-ul meciului selectat in tabel (null = niciun meci selectat)
    private int? idMeciSelectat = null;

    // ------------------------------------------------------------------
    //  Incarcarea datelor
    // ------------------------------------------------------------------

    // Umple listele derulante ale tabului Meciuri
    private void IncarcaListeMeciuri()
    {
        // --- filtre de cautare ---
        DataTable sezoane = CitesteTabel("SELECT denumire FROM sezon ORDER BY denumire DESC");
        DataRow toateSezoanele = sezoane.NewRow();
        toateSezoanele["denumire"] = "(toate)";
        sezoane.Rows.InsertAt(toateSezoanele, 0);
        cmbMCautSezon.DisplayMember = "denumire";
        cmbMCautSezon.ValueMember = "denumire";
        cmbMCautSezon.DataSource = sezoane;

        // id_stadion il folosim ca sa propunem automat stadionul echipei gazda
        DataTable echipe = CitesteTabel("SELECT id_echipa, nume, id_stadion FROM echipa ORDER BY nume");

        DataTable echipeCautare = echipe.Copy();
        DataRow toateEchipele = echipeCautare.NewRow();
        toateEchipele["id_echipa"] = 0;
        toateEchipele["nume"] = "(toate)";
        echipeCautare.Rows.InsertAt(toateEchipele, 0);
        cmbMCautEchipa.DisplayMember = "nume";
        cmbMCautEchipa.ValueMember = "nume";       // vederea v_detalii_meciuri contine numele echipelor
        cmbMCautEchipa.DataSource = echipeCautare;

        // --- formular ---
        // Copy(): fiecare lista are tabelul ei, altfel gazda si oaspetele s-ar schimba impreuna
        cmbMGazda.DisplayMember = "nume";
        cmbMGazda.ValueMember = "id_echipa";
        cmbMGazda.DataSource = echipe.Copy();

        cmbMOaspete.DisplayMember = "nume";
        cmbMOaspete.ValueMember = "id_echipa";
        cmbMOaspete.DataSource = echipe.Copy();

        // etapa = sezon + faza + numar (JOIN intre etapa si sezon)
        DataTable etape = CitesteTabel(
            @"SELECT et.id_etapa,
                     sz.denumire || '  /  ' || et.faza || '  /  etapa ' || et.numar_etapa AS descriere
              FROM etapa et
              JOIN sezon sz ON et.id_sezon = sz.id_sezon
              ORDER BY sz.denumire DESC, et.faza, et.numar_etapa");
        cmbMEtapa.DisplayMember = "descriere";
        cmbMEtapa.ValueMember = "id_etapa";
        cmbMEtapa.DataSource = etape;

        DataTable stadioane = CitesteTabel("SELECT id_stadion, nume FROM stadion ORDER BY nume");
        DataRow necunoscut = stadioane.NewRow();
        necunoscut["id_stadion"] = 0;
        necunoscut["nume"] = "(necunoscut)";
        stadioane.Rows.InsertAt(necunoscut, 0);
        cmbMStadion.DisplayMember = "nume";
        cmbMStadion.ValueMember = "id_stadion";
        cmbMStadion.DataSource = stadioane;

        GolesteFormularMeci();
    }

    // Citeste meciurile din VEDEREA v_detalii_meciuri (cerinta 5e), cu filtrele alese
    private void IncarcaMeciuri()
    {
        string sql = "SELECT * FROM v_detalii_meciuri";

        var conditii = new List<string>();
        var parametri = new List<NpgsqlParameter>();

        if (cmbMCautSezon.SelectedIndex > 0)
        {
            conditii.Add("sezon = @sezon");
            parametri.Add(new NpgsqlParameter("sezon", cmbMCautSezon.SelectedValue.ToString()));
        }
        if (cmbMCautEchipa.SelectedIndex > 0)
        {
            conditii.Add("(gazda = @echipa OR oaspete = @echipa)");   // echipa a jucat acasa SAU in deplasare
            parametri.Add(new NpgsqlParameter("echipa", cmbMCautEchipa.SelectedValue.ToString()));
        }

        if (conditii.Count > 0)
            sql += " WHERE " + string.Join(" AND ", conditii);
        sql += " ORDER BY data_ora DESC";

        DataTable meciuri = CitesteTabel(sql, parametri.ToArray());
        dgvMeciuri.DataSource = meciuri;
        FormateazaTabelMeciuri();
        dgvMeciuri.ClearSelection();
        nrMeciuri = meciuri.Rows.Count;
        AfiseazaNrRezultate();
    }

    private void FormateazaTabelMeciuri()
    {
        dgvMeciuri.Columns["id_meci"].HeaderText = "ID";
        dgvMeciuri.Columns["sezon"].HeaderText = "Sezon";
        dgvMeciuri.Columns["faza"].HeaderText = "Faza";
        dgvMeciuri.Columns["numar_etapa"].HeaderText = "Etapa";
        dgvMeciuri.Columns["data_ora"].HeaderText = "Data si ora";
        dgvMeciuri.Columns["data_ora"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
        dgvMeciuri.Columns["gazda"].HeaderText = "Gazda";
        dgvMeciuri.Columns["scor"].HeaderText = "Scor";
        dgvMeciuri.Columns["scor"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dgvMeciuri.Columns["oaspete"].HeaderText = "Oaspete";
        dgvMeciuri.Columns["stadion"].HeaderText = "Stadion";
        dgvMeciuri.Columns["spectatori"].HeaderText = "Spectatori";
        dgvMeciuri.Columns["spectatori"].DefaultCellStyle.Format = "N0";

        dgvMeciuri.Columns["id_meci"].FillWeight = 35;
        dgvMeciuri.Columns["numar_etapa"].FillWeight = 40;
        dgvMeciuri.Columns["scor"].FillWeight = 40;
    }

    // ------------------------------------------------------------------
    //  Butoane si formular
    // ------------------------------------------------------------------

    private void btnMCauta_Click(object sender, EventArgs e)
    {
        try { IncarcaMeciuri(); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void btnMReseteaza_Click(object sender, EventArgs e)
    {
        cmbMCautSezon.SelectedIndex = 0;
        cmbMCautEchipa.SelectedIndex = 0;
        btnMCauta_Click(sender, e);
    }

    // Cand alegi echipa gazda, propunem automat stadionul ei
    private void cmbMGazda_SelectionChangeCommitted(object sender, EventArgs e)
    {
        if (cmbMGazda.SelectedItem is DataRowView echipa && echipa["id_stadion"] != DBNull.Value)
            cmbMStadion.SelectedValue = Convert.ToInt32(echipa["id_stadion"]);
    }

    // Click pe un meci -> citim TOATE coloanele lui din tabelul meci (cu ID-uri, nu cu nume)
    private void dgvMeciuri_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        idMeciSelectat = Convert.ToInt32(dgvMeciuri.Rows[e.RowIndex].Cells["id_meci"].Value);
        try
        {
            using var conexiune = Db.Conectare();
            using var comanda = new NpgsqlCommand(
                @"SELECT id_etapa, data_ora, id_echipa_gazda, id_echipa_oaspete,
                         goluri_gazda, goluri_oaspete, id_stadion, spectatori
                  FROM meci WHERE id_meci = @id_meci", conexiune);
            comanda.Parameters.AddWithValue("id_meci", idMeciSelectat.Value);

            // ExecuteReader = citim rezultatul rand cu rand (aici e un singur rand)
            using var cititor = comanda.ExecuteReader();
            if (!cititor.Read()) return;

            cmbMEtapa.SelectedValue = cititor.GetInt32(0);
            dtpMData.Value = cititor.GetDateTime(1);
            cmbMGazda.SelectedValue = cititor.GetInt32(2);
            cmbMOaspete.SelectedValue = cititor.GetInt32(3);
            txtMGoluriGazda.Text = cititor.IsDBNull(4) ? "" : cititor.GetInt32(4).ToString();
            txtMGoluriOaspete.Text = cititor.IsDBNull(5) ? "" : cititor.GetInt32(5).ToString();
            cmbMStadion.SelectedValue = cititor.IsDBNull(6) ? 0 : cititor.GetInt32(6);
            txtMSpectatori.Text = cititor.IsDBNull(7) ? "" : cititor.GetInt32(7).ToString();

            lblMSelectat.Text = $"Meci selectat: ID {idMeciSelectat}";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Citeste un numar optional (gol = NULL); refuza textul care nu e numar intreg >= 0
    private static bool CitesteNumarOptional(string text, string camp, out object valoare)
    {
        valoare = DBNull.Value;
        text = text.Trim();
        if (text == "") return true;

        if (!int.TryParse(text.Replace(".", ""), out int numar) || numar < 0)
        {
            Avertizare($"Campul \"{camp}\" trebuie sa fie un numar intreg pozitiv (sau gol).");
            return false;
        }
        valoare = numar;
        return true;
    }

    // Verifica formularul si construieste parametrii pentru INSERT / UPDATE
    private bool CitesteFormularMeci(out List<NpgsqlParameter> parametri)
    {
        parametri = null;

        if (cmbMEtapa.SelectedIndex < 0 || cmbMGazda.SelectedIndex < 0 || cmbMOaspete.SelectedIndex < 0)
        {
            Avertizare("Alege etapa, echipa gazda si echipa oaspete.");
            return false;
        }

        int idGazda = Convert.ToInt32(cmbMGazda.SelectedValue);
        int idOaspete = Convert.ToInt32(cmbMOaspete.SelectedValue);
        if (idGazda == idOaspete)   // aceeasi regula ca CHECK (id_echipa_gazda <> id_echipa_oaspete)
        {
            Avertizare("O echipa nu poate juca impotriva ei insesi.");
            return false;
        }

        if (!CitesteNumarOptional(txtMGoluriGazda.Text, "Goluri gazda", out object goluriGazda)) return false;
        if (!CitesteNumarOptional(txtMGoluriOaspete.Text, "Goluri oaspete", out object goluriOaspete)) return false;
        if (!CitesteNumarOptional(txtMSpectatori.Text, "Spectatori", out object spectatori)) return false;

        // scorul se completeaza intreg (meci jucat) sau deloc (meci care urmeaza)
        if ((goluriGazda == DBNull.Value) != (goluriOaspete == DBNull.Value))
        {
            Avertizare("Completeaza ambele scoruri (meci jucat) sau lasa-le pe amandoua goale (meci viitor).");
            return false;
        }

        int idStadion = Convert.ToInt32(cmbMStadion.SelectedValue);

        // secundele le punem 0, ca sa ramana doar data, ora si minutul
        DateTime d = dtpMData.Value;
        DateTime dataOra = new DateTime(d.Year, d.Month, d.Day, d.Hour, d.Minute, 0);

        parametri = new List<NpgsqlParameter>
        {
            new NpgsqlParameter("data_ora", NpgsqlDbType.Timestamp) { Value = dataOra },
            new NpgsqlParameter("id_echipa_gazda", idGazda),
            new NpgsqlParameter("id_echipa_oaspete", idOaspete),
            new NpgsqlParameter("goluri_gazda", goluriGazda),
            new NpgsqlParameter("goluri_oaspete", goluriOaspete),
            new NpgsqlParameter("spectatori", spectatori),
            new NpgsqlParameter("id_stadion", idStadion == 0 ? (object)DBNull.Value : idStadion),
            new NpgsqlParameter("id_etapa", Convert.ToInt32(cmbMEtapa.SelectedValue))
        };
        return true;
    }

    private void btnMAdauga_Click(object sender, EventArgs e)
    {
        if (!CitesteFormularMeci(out var parametri)) return;

        string sql = @"INSERT INTO meci (data_ora, id_echipa_gazda, id_echipa_oaspete, goluri_gazda,
                                         goluri_oaspete, spectatori, id_stadion, id_etapa)
                       VALUES (@data_ora, @id_echipa_gazda, @id_echipa_oaspete, @goluri_gazda,
                               @goluri_oaspete, @spectatori, @id_stadion, @id_etapa)";

        if (ExecutaComanda(sql, parametri.ToArray()))
        {
            Informare("Meciul a fost adaugat.");
            GolesteFormularMeci();
            btnMCauta_Click(sender, e);
        }
    }

    private void btnMModifica_Click(object sender, EventArgs e)
    {
        if (idMeciSelectat == null)
        {
            Avertizare("Selecteaza mai intai un meci din tabel.");
            return;
        }
        if (!CitesteFormularMeci(out var parametri)) return;
        parametri.Add(new NpgsqlParameter("id_meci", idMeciSelectat.Value));

        string sql = @"UPDATE meci
                       SET data_ora = @data_ora, id_echipa_gazda = @id_echipa_gazda,
                           id_echipa_oaspete = @id_echipa_oaspete, goluri_gazda = @goluri_gazda,
                           goluri_oaspete = @goluri_oaspete, spectatori = @spectatori,
                           id_stadion = @id_stadion, id_etapa = @id_etapa
                       WHERE id_meci = @id_meci";

        if (ExecutaComanda(sql, parametri.ToArray()))
        {
            Informare("Meciul a fost modificat.");
            GolesteFormularMeci();
            btnMCauta_Click(sender, e);
        }
    }

    private void btnMSterge_Click(object sender, EventArgs e)
    {
        if (idMeciSelectat == null)
        {
            Avertizare("Selecteaza mai intai un meci din tabel.");
            return;
        }

        DialogResult raspuns = MessageBox.Show(
            $"Sigur stergi meciul {cmbMGazda.Text} - {cmbMOaspete.Text}?\n\n" +
            "Se vor sterge automat si participarile jucatorilor si arbitrii meciului (ON DELETE CASCADE).",
            "Confirmare stergere", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (raspuns != DialogResult.Yes) return;

        string sql = "DELETE FROM meci WHERE id_meci = @id_meci";
        var parametri = new[] { new NpgsqlParameter("id_meci", idMeciSelectat.Value) };

        if (ExecutaComanda(sql, parametri))
        {
            Informare("Meciul a fost sters.");
            GolesteFormularMeci();
            btnMCauta_Click(sender, e);
        }
    }

    private void btnMGoleste_Click(object sender, EventArgs e)
    {
        GolesteFormularMeci();
    }

    private void GolesteFormularMeci()
    {
        idMeciSelectat = null;
        if (cmbMEtapa.Items.Count > 0) cmbMEtapa.SelectedIndex = 0;
        dtpMData.Value = DateTime.Today.AddHours(20);   // meciurile incep des la 20:00
        if (cmbMGazda.Items.Count > 0) cmbMGazda.SelectedIndex = -1;
        if (cmbMOaspete.Items.Count > 0) cmbMOaspete.SelectedIndex = -1;
        txtMGoluriGazda.Text = "";
        txtMGoluriOaspete.Text = "";
        if (cmbMStadion.Items.Count > 0) cmbMStadion.SelectedIndex = 0;
        txtMSpectatori.Text = "";
        lblMSelectat.Text = "Niciun meci selectat (completeaza si apasa Adauga)";
        dgvMeciuri.ClearSelection();
    }
}
