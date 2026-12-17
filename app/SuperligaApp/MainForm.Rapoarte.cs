using System.Data;
using Npgsql;

namespace SuperligaApp;

// Tot clasa MainForm: aici sunt tabele de raport "Clasament" si "Marcatori".
// Ele doar AFISEAZA date (nu modifica nimic in baza de date).
public partial class MainForm
{
    private int nrClasament = 0;
    private int nrMarcatori = 0;

    // ------------------------------------------------------------------
    //  Tabul Clasament (din vederea v_clasament_2026_2027)
    // ------------------------------------------------------------------

    private void IncarcaClasament()
    {
        // ROW_NUMBER() numeroteaza randurile in ordinea clasamentului: 1, 2, 3...
        // la egalitate de puncte decide golaverajul, apoi golurile marcate
        string sql = @"SELECT ROW_NUMBER() OVER (ORDER BY puncte DESC,
                                                       goluri_marcate - goluri_primite DESC,
                                                       goluri_marcate DESC) AS loc,
                              echipa, meciuri, victorii, egaluri, infrangeri,
                              goluri_marcate, goluri_primite,
                              goluri_marcate - goluri_primite AS golaveraj,
                              puncte
                       FROM v_clasament_2026_2027
                       ORDER BY loc";

        DataTable clasament = CitesteTabel(sql);
        dgvClasament.DataSource = clasament;

        dgvClasament.Columns["loc"].HeaderText = "Loc";
        dgvClasament.Columns["echipa"].HeaderText = "Echipa";
        dgvClasament.Columns["meciuri"].HeaderText = "M";
        dgvClasament.Columns["victorii"].HeaderText = "V";
        dgvClasament.Columns["egaluri"].HeaderText = "E";
        dgvClasament.Columns["infrangeri"].HeaderText = "I";
        dgvClasament.Columns["goluri_marcate"].HeaderText = "Goluri marcate";
        dgvClasament.Columns["goluri_primite"].HeaderText = "Goluri primite";
        dgvClasament.Columns["golaveraj"].HeaderText = "Golaveraj";
        dgvClasament.Columns["puncte"].HeaderText = "Puncte";

        dgvClasament.Columns["echipa"].FillWeight = 250;
        dgvClasament.Columns["puncte"].DefaultCellStyle.Font = new Font(dgvClasament.Font, FontStyle.Bold);
        foreach (DataGridViewColumn coloana in dgvClasament.Columns)
            if (coloana.Name != "echipa")
                coloana.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

        // liderul clasamentului colorat cu verde deschis
        if (dgvClasament.Rows.Count > 0)
            dgvClasament.Rows[0].DefaultCellStyle.BackColor = Color.FromArgb(214, 240, 214);

        dgvClasament.ClearSelection();
        nrClasament = clasament.Rows.Count;
        AfiseazaNrRezultate();
    }

    private void btnCReincarca_Click(object sender, EventArgs e)
    {
        try { IncarcaClasament(); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    // ------------------------------------------------------------------
    //  Tabul Marcatori (JOIN + SUM + COUNT + GROUP BY + HAVING)
    // ------------------------------------------------------------------

    private void IncarcaListeMarcatori()
    {
        DataTable sezoane = CitesteTabel("SELECT denumire FROM sezon ORDER BY denumire DESC");
        DataRow toate = sezoane.NewRow();
        toate["denumire"] = "(toate)";
        sezoane.Rows.InsertAt(toate, 0);
        cmbGCautSezon.DisplayMember = "denumire";
        cmbGCautSezon.ValueMember = "denumire";
        cmbGCautSezon.DataSource = sezoane;

        DataTable echipe = CitesteTabel("SELECT id_echipa, nume FROM echipa ORDER BY nume");
        DataRow toateEchipele = echipe.NewRow();
        toateEchipele["id_echipa"] = 0;
        toateEchipele["nume"] = "(toate)";
        echipe.Rows.InsertAt(toateEchipele, 0);
        cmbGCautEchipa.DisplayMember = "nume";
        cmbGCautEchipa.ValueMember = "id_echipa";
        cmbGCautEchipa.DataSource = echipe;
    }

    private void IncarcaMarcatori()
    {
        var conditii = new List<string>();
        var parametri = new List<NpgsqlParameter>();

        if (cmbGCautSezon.SelectedIndex > 0)
        {
            conditii.Add("sz.denumire = @sezon");
            parametri.Add(new NpgsqlParameter("sezon", cmbGCautSezon.SelectedValue.ToString()));
        }
        int idEchipa = Convert.ToInt32(cmbGCautEchipa.SelectedValue);
        if (idEchipa != 0)
        {
            conditii.Add("e.id_echipa = @id_echipa");
            parametri.Add(new NpgsqlParameter("id_echipa", idEchipa));
        }
        string where = conditii.Count > 0 ? "WHERE " + string.Join(" AND ", conditii) : "";

        // aceeasi idee ca interogarea marcatorilor din superliga.sql,
        // plus legatura cu meci -> etapa -> sezon pentru filtrul pe sezon
        string sql = $@"SELECT j.nume || ' ' || j.prenume AS jucator,
                               e.nume AS echipa,
                               COUNT(*) AS meciuri,
                               SUM(p.minute_jucate) AS minute,
                               SUM(p.goluri) AS goluri
                        FROM participare p
                        JOIN jucator j ON p.id_jucator = j.id_jucator
                        JOIN echipa e ON j.id_echipa = e.id_echipa
                        JOIN meci m ON p.id_meci = m.id_meci
                        JOIN etapa et ON m.id_etapa = et.id_etapa
                        JOIN sezon sz ON et.id_sezon = sz.id_sezon
                        {where}
                        GROUP BY j.id_jucator, j.nume, j.prenume, e.nume
                        HAVING SUM(p.goluri) > 0
                        ORDER BY goluri DESC, jucator";

        DataTable marcatori = CitesteTabel(sql, parametri.ToArray());
        dgvMarcatori.DataSource = marcatori;

        dgvMarcatori.Columns["jucator"].HeaderText = "Jucator";
        dgvMarcatori.Columns["echipa"].HeaderText = "Echipa";
        dgvMarcatori.Columns["meciuri"].HeaderText = "Meciuri jucate";
        dgvMarcatori.Columns["minute"].HeaderText = "Minute";
        dgvMarcatori.Columns["goluri"].HeaderText = "Goluri";
        dgvMarcatori.Columns["goluri"].DefaultCellStyle.Font = new Font(dgvMarcatori.Font, FontStyle.Bold);
        foreach (string nume in new[] { "meciuri", "minute", "goluri" })
            dgvMarcatori.Columns[nume].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

        dgvMarcatori.ClearSelection();
        nrMarcatori = marcatori.Rows.Count;
        AfiseazaNrRezultate();
    }

    private void btnGCauta_Click(object sender, EventArgs e)
    {
        try { IncarcaMarcatori(); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void btnGReseteaza_Click(object sender, EventArgs e)
    {
        cmbGCautSezon.SelectedIndex = 0;
        cmbGCautEchipa.SelectedIndex = 0;
        btnGCauta_Click(sender, e);
    }
}
