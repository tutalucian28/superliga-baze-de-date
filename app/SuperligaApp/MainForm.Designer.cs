namespace SuperligaApp;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        tabControl = new TabControl();
        tabJucatori = new TabPage();
        tabMeciuri = new TabPage();
        tabClasament = new TabPage();
        tabMarcatori = new TabPage();
        statusStrip = new StatusStrip();
        lblConexiune = new ToolStripStatusLabel();
        lblNrRezultate = new ToolStripStatusLabel();
        dgvJucatori = new DataGridView();
        grpDate = new GroupBox();
        grpCautare = new GroupBox();
        lblCautNume = new Label();
        txtCautNume = new TextBox();
        lblCautEchipa = new Label();
        cmbCautEchipa = new ComboBox();
        lblCautPost = new Label();
        cmbCautPost = new ComboBox();
        btnCauta = new Button();
        btnReseteaza = new Button();
        lblNume = new Label();
        txtNume = new TextBox();
        lblPrenume = new Label();
        txtPrenume = new TextBox();
        lblDataNasterii = new Label();
        dtpDataNasterii = new DateTimePicker();
        lblNationalitate = new Label();
        txtNationalitate = new TextBox();
        lblPost = new Label();
        cmbPost = new ComboBox();
        lblTricou = new Label();
        txtTricou = new TextBox();
        lblEchipa = new Label();
        cmbEchipa = new ComboBox();
        lblSelectat = new Label();
        btnAdauga = new Button();
        btnModifica = new Button();
        btnSterge = new Button();
        btnGoleste = new Button();
        dgvMeciuri = new DataGridView();
        grpMDate = new GroupBox();
        grpMCautare = new GroupBox();
        lblMCautSezon = new Label();
        cmbMCautSezon = new ComboBox();
        lblMCautEchipa = new Label();
        cmbMCautEchipa = new ComboBox();
        btnMCauta = new Button();
        btnMReseteaza = new Button();
        lblMEtapa = new Label();
        cmbMEtapa = new ComboBox();
        lblMData = new Label();
        dtpMData = new DateTimePicker();
        lblMGazda = new Label();
        cmbMGazda = new ComboBox();
        lblMOaspete = new Label();
        cmbMOaspete = new ComboBox();
        lblMScor = new Label();
        txtMGoluriGazda = new TextBox();
        lblMLinie = new Label();
        txtMGoluriOaspete = new TextBox();
        lblMStadion = new Label();
        cmbMStadion = new ComboBox();
        lblMSpectatori = new Label();
        txtMSpectatori = new TextBox();
        lblMSelectat = new Label();
        btnMAdauga = new Button();
        btnMModifica = new Button();
        btnMSterge = new Button();
        btnMGoleste = new Button();
        dgvClasament = new DataGridView();
        grpCInfo = new GroupBox();
        lblCInfo = new Label();
        btnCReincarca = new Button();
        dgvMarcatori = new DataGridView();
        grpGCautare = new GroupBox();
        lblGCautSezon = new Label();
        cmbGCautSezon = new ComboBox();
        lblGCautEchipa = new Label();
        cmbGCautEchipa = new ComboBox();
        btnGCauta = new Button();
        btnGReseteaza = new Button();
        tabControl.SuspendLayout();
        tabJucatori.SuspendLayout();
        tabMeciuri.SuspendLayout();
        tabClasament.SuspendLayout();
        tabMarcatori.SuspendLayout();
        grpDate.SuspendLayout();
        grpCautare.SuspendLayout();
        grpMDate.SuspendLayout();
        grpMCautare.SuspendLayout();
        grpCInfo.SuspendLayout();
        grpGCautare.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvJucatori).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvMeciuri).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvClasament).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvMarcatori).BeginInit();
        statusStrip.SuspendLayout();
        SuspendLayout();
        //
        // tabControl
        //
        tabControl.Controls.Add(tabJucatori);
        tabControl.Controls.Add(tabMeciuri);
        tabControl.Controls.Add(tabClasament);
        tabControl.Controls.Add(tabMarcatori);
        tabControl.Dock = DockStyle.Fill;
        tabControl.Location = new Point(0, 0);
        tabControl.Name = "tabControl";
        tabControl.Size = new Size(1080, 658);
        tabControl.Padding = new Point(14, 5);
        tabControl.SelectedIndexChanged += tabControl_SelectedIndexChanged;
        //
        // tabJucatori
        //
        tabJucatori.BackColor = Color.White;
        tabJucatori.Name = "tabJucatori";
        tabJucatori.Location = new Point(4, 30);
        tabJucatori.Padding = new Padding(10);
        tabJucatori.Size = new Size(1072, 624);
        tabJucatori.Text = "Jucatori";
        //
        // tabMeciuri
        //
        tabMeciuri.BackColor = Color.White;
        tabMeciuri.Name = "tabMeciuri";
        tabMeciuri.Location = new Point(4, 30);
        tabMeciuri.Padding = new Padding(10);
        tabMeciuri.Size = new Size(1072, 624);
        tabMeciuri.Text = "Meciuri";
        //
        // tabClasament
        //
        tabClasament.BackColor = Color.White;
        tabClasament.Name = "tabClasament";
        tabClasament.Location = new Point(4, 30);
        tabClasament.Padding = new Padding(10);
        tabClasament.Size = new Size(1072, 624);
        tabClasament.Text = "Clasament";
        //
        // tabMarcatori
        //
        tabMarcatori.BackColor = Color.White;
        tabMarcatori.Name = "tabMarcatori";
        tabMarcatori.Location = new Point(4, 30);
        tabMarcatori.Padding = new Padding(10);
        tabMarcatori.Size = new Size(1072, 624);
        tabMarcatori.Text = "Marcatori";
        //
        // dgvJucatori
        //
        dgvJucatori.AllowUserToAddRows = false;
        dgvJucatori.AllowUserToDeleteRows = false;
        dgvJucatori.Dock = DockStyle.Fill;
        dgvJucatori.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvJucatori.BackgroundColor = Color.White;
        dgvJucatori.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvJucatori.MultiSelect = false;
        dgvJucatori.Name = "dgvJucatori";
        dgvJucatori.ReadOnly = true;
        dgvJucatori.RowHeadersVisible = false;
        dgvJucatori.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvJucatori.CellClick += dgvJucatori_CellClick;
        tabJucatori.Controls.Add(dgvJucatori);
        //
        // grpDate
        //
        grpDate.Dock = DockStyle.Top;
        grpDate.Name = "grpDate";
        grpDate.Size = new Size(1052, 180);
        grpDate.Text = "Date jucator";
        tabJucatori.Controls.Add(grpDate);
        //
        // grpCautare
        //
        grpCautare.Dock = DockStyle.Top;
        grpCautare.Name = "grpCautare";
        grpCautare.Size = new Size(1052, 72);
        grpCautare.Text = "Cautare (unul sau mai multe criterii)";
        tabJucatori.Controls.Add(grpCautare);
        //
        // lblCautNume
        //
        lblCautNume.AutoSize = true;
        lblCautNume.Location = new Point(14, 30);
        lblCautNume.Name = "lblCautNume";
        lblCautNume.Text = "Nume:";
        grpCautare.Controls.Add(lblCautNume);
        //
        // txtCautNume
        //
        txtCautNume.Location = new Point(64, 26);
        txtCautNume.Name = "txtCautNume";
        txtCautNume.Size = new Size(180, 25);
        grpCautare.Controls.Add(txtCautNume);
        //
        // lblCautEchipa
        //
        lblCautEchipa.AutoSize = true;
        lblCautEchipa.Location = new Point(262, 30);
        lblCautEchipa.Name = "lblCautEchipa";
        lblCautEchipa.Text = "Echipa:";
        grpCautare.Controls.Add(lblCautEchipa);
        //
        // cmbCautEchipa
        //
        cmbCautEchipa.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCautEchipa.Location = new Point(322, 26);
        cmbCautEchipa.Name = "cmbCautEchipa";
        cmbCautEchipa.Size = new Size(210, 25);
        grpCautare.Controls.Add(cmbCautEchipa);
        //
        // lblCautPost
        //
        lblCautPost.AutoSize = true;
        lblCautPost.Location = new Point(550, 30);
        lblCautPost.Name = "lblCautPost";
        lblCautPost.Text = "Post:";
        grpCautare.Controls.Add(lblCautPost);
        //
        // cmbCautPost
        //
        cmbCautPost.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCautPost.Location = new Point(594, 26);
        cmbCautPost.Name = "cmbCautPost";
        cmbCautPost.Size = new Size(130, 25);
        grpCautare.Controls.Add(cmbCautPost);
        //
        // btnCauta
        //
        btnCauta.Location = new Point(746, 23);
        btnCauta.Name = "btnCauta";
        btnCauta.Size = new Size(100, 30);
        btnCauta.Text = "Cauta";
        btnCauta.BackColor = Color.FromArgb(31, 78, 140);
        btnCauta.ForeColor = Color.White;
        btnCauta.FlatStyle = FlatStyle.Flat;
        btnCauta.UseVisualStyleBackColor = false;
        btnCauta.Click += btnCauta_Click;
        grpCautare.Controls.Add(btnCauta);
        //
        // btnReseteaza
        //
        btnReseteaza.Location = new Point(854, 23);
        btnReseteaza.Name = "btnReseteaza";
        btnReseteaza.Size = new Size(100, 30);
        btnReseteaza.Text = "Reseteaza";
        btnReseteaza.UseVisualStyleBackColor = true;
        btnReseteaza.Click += btnReseteaza_Click;
        grpCautare.Controls.Add(btnReseteaza);
        //
        // lblNume
        //
        lblNume.AutoSize = true;
        lblNume.Location = new Point(14, 32);
        lblNume.Name = "lblNume";
        lblNume.Text = "Nume:";
        grpDate.Controls.Add(lblNume);
        //
        // txtNume
        //
        txtNume.Location = new Point(120, 28);
        txtNume.Name = "txtNume";
        txtNume.Size = new Size(200, 25);
        grpDate.Controls.Add(txtNume);
        //
        // lblPrenume
        //
        lblPrenume.AutoSize = true;
        lblPrenume.Location = new Point(345, 32);
        lblPrenume.Name = "lblPrenume";
        lblPrenume.Text = "Prenume:";
        grpDate.Controls.Add(lblPrenume);
        //
        // txtPrenume
        //
        txtPrenume.Location = new Point(450, 28);
        txtPrenume.Name = "txtPrenume";
        txtPrenume.Size = new Size(200, 25);
        grpDate.Controls.Add(txtPrenume);
        //
        // lblDataNasterii
        //
        lblDataNasterii.AutoSize = true;
        lblDataNasterii.Location = new Point(675, 32);
        lblDataNasterii.Name = "lblDataNasterii";
        lblDataNasterii.Text = "Data nasterii:";
        grpDate.Controls.Add(lblDataNasterii);
        //
        // dtpDataNasterii
        //
        dtpDataNasterii.CustomFormat = "dd.MM.yyyy";
        dtpDataNasterii.Format = DateTimePickerFormat.Custom;
        dtpDataNasterii.Location = new Point(780, 28);
        dtpDataNasterii.Name = "dtpDataNasterii";
        dtpDataNasterii.Size = new Size(130, 25);
        dtpDataNasterii.Value = new DateTime(2000, 1, 1, 0, 0, 0, 0);
        grpDate.Controls.Add(dtpDataNasterii);
        //
        // lblNationalitate
        //
        lblNationalitate.AutoSize = true;
        lblNationalitate.Location = new Point(14, 66);
        lblNationalitate.Name = "lblNationalitate";
        lblNationalitate.Text = "Nationalitate:";
        grpDate.Controls.Add(lblNationalitate);
        //
        // txtNationalitate
        //
        txtNationalitate.Location = new Point(120, 62);
        txtNationalitate.Name = "txtNationalitate";
        txtNationalitate.Size = new Size(200, 25);
        txtNationalitate.Text = "Romania";
        grpDate.Controls.Add(txtNationalitate);
        //
        // lblPost
        //
        lblPost.AutoSize = true;
        lblPost.Location = new Point(345, 66);
        lblPost.Name = "lblPost";
        lblPost.Text = "Post:";
        grpDate.Controls.Add(lblPost);
        //
        // cmbPost
        //
        cmbPost.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPost.Location = new Point(450, 62);
        cmbPost.Name = "cmbPost";
        cmbPost.Size = new Size(200, 25);
        grpDate.Controls.Add(cmbPost);
        //
        // lblTricou
        //
        lblTricou.AutoSize = true;
        lblTricou.Location = new Point(675, 66);
        lblTricou.Name = "lblTricou";
        lblTricou.Text = "Numar tricou:";
        grpDate.Controls.Add(lblTricou);
        //
        // txtTricou
        //
        txtTricou.Location = new Point(780, 62);
        txtTricou.Name = "txtTricou";
        txtTricou.Size = new Size(60, 25);
        grpDate.Controls.Add(txtTricou);
        //
        // lblEchipa
        //
        lblEchipa.AutoSize = true;
        lblEchipa.Location = new Point(14, 100);
        lblEchipa.Name = "lblEchipa";
        lblEchipa.Text = "Echipa:";
        grpDate.Controls.Add(lblEchipa);
        //
        // cmbEchipa
        //
        cmbEchipa.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbEchipa.Location = new Point(120, 96);
        cmbEchipa.Name = "cmbEchipa";
        cmbEchipa.Size = new Size(200, 25);
        grpDate.Controls.Add(cmbEchipa);
        //
        // lblSelectat
        //
        lblSelectat.AutoSize = true;
        lblSelectat.Location = new Point(14, 136);
        lblSelectat.Name = "lblSelectat";
        lblSelectat.Text = "Niciun jucator selectat (completeaza si apasa Adauga)";
        grpDate.Controls.Add(lblSelectat);
        //
        // btnAdauga
        //
        btnAdauga.Location = new Point(560, 128);
        btnAdauga.Name = "btnAdauga";
        btnAdauga.Size = new Size(90, 30);
        btnAdauga.Text = "Adauga";
        btnAdauga.BackColor = Color.FromArgb(31, 78, 140);
        btnAdauga.ForeColor = Color.White;
        btnAdauga.FlatStyle = FlatStyle.Flat;
        btnAdauga.UseVisualStyleBackColor = false;
        btnAdauga.Click += btnAdauga_Click;
        grpDate.Controls.Add(btnAdauga);
        //
        // btnModifica
        //
        btnModifica.Location = new Point(658, 128);
        btnModifica.Name = "btnModifica";
        btnModifica.Size = new Size(90, 30);
        btnModifica.Text = "Modifica";
        btnModifica.UseVisualStyleBackColor = true;
        btnModifica.Click += btnModifica_Click;
        grpDate.Controls.Add(btnModifica);
        //
        // btnSterge
        //
        btnSterge.Location = new Point(756, 128);
        btnSterge.Name = "btnSterge";
        btnSterge.Size = new Size(90, 30);
        btnSterge.Text = "Sterge";
        btnSterge.BackColor = Color.FromArgb(184, 58, 58);
        btnSterge.ForeColor = Color.White;
        btnSterge.FlatStyle = FlatStyle.Flat;
        btnSterge.UseVisualStyleBackColor = false;
        btnSterge.Click += btnSterge_Click;
        grpDate.Controls.Add(btnSterge);
        //
        // btnGoleste
        //
        btnGoleste.Location = new Point(854, 128);
        btnGoleste.Name = "btnGoleste";
        btnGoleste.Size = new Size(150, 30);
        btnGoleste.Text = "Goleste formularul";
        btnGoleste.UseVisualStyleBackColor = true;
        btnGoleste.Click += btnGoleste_Click;
        grpDate.Controls.Add(btnGoleste);
        //
        // dgvMeciuri
        //
        dgvMeciuri.AllowUserToAddRows = false;
        dgvMeciuri.AllowUserToDeleteRows = false;
        dgvMeciuri.Dock = DockStyle.Fill;
        dgvMeciuri.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvMeciuri.BackgroundColor = Color.White;
        dgvMeciuri.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvMeciuri.MultiSelect = false;
        dgvMeciuri.Name = "dgvMeciuri";
        dgvMeciuri.ReadOnly = true;
        dgvMeciuri.RowHeadersVisible = false;
        dgvMeciuri.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvMeciuri.CellClick += dgvMeciuri_CellClick;
        tabMeciuri.Controls.Add(dgvMeciuri);
        //
        // grpMDate
        //
        grpMDate.Dock = DockStyle.Top;
        grpMDate.Name = "grpMDate";
        grpMDate.Size = new Size(1052, 180);
        grpMDate.Text = "Date meci";
        tabMeciuri.Controls.Add(grpMDate);
        //
        // grpMCautare
        //
        grpMCautare.Dock = DockStyle.Top;
        grpMCautare.Name = "grpMCautare";
        grpMCautare.Size = new Size(1052, 72);
        grpMCautare.Text = "Filtrare meciuri";
        tabMeciuri.Controls.Add(grpMCautare);
        //
        // lblMCautSezon
        //
        lblMCautSezon.AutoSize = true;
        lblMCautSezon.Location = new Point(14, 30);
        lblMCautSezon.Name = "lblMCautSezon";
        lblMCautSezon.Text = "Sezon:";
        grpMCautare.Controls.Add(lblMCautSezon);
        //
        // cmbMCautSezon
        //
        cmbMCautSezon.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbMCautSezon.Location = new Point(64, 26);
        cmbMCautSezon.Name = "cmbMCautSezon";
        cmbMCautSezon.Size = new Size(140, 25);
        grpMCautare.Controls.Add(cmbMCautSezon);
        //
        // lblMCautEchipa
        //
        lblMCautEchipa.AutoSize = true;
        lblMCautEchipa.Location = new Point(224, 30);
        lblMCautEchipa.Name = "lblMCautEchipa";
        lblMCautEchipa.Text = "Echipa:";
        grpMCautare.Controls.Add(lblMCautEchipa);
        //
        // cmbMCautEchipa
        //
        cmbMCautEchipa.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbMCautEchipa.Location = new Point(284, 26);
        cmbMCautEchipa.Name = "cmbMCautEchipa";
        cmbMCautEchipa.Size = new Size(210, 25);
        grpMCautare.Controls.Add(cmbMCautEchipa);
        //
        // btnMCauta
        //
        btnMCauta.Location = new Point(746, 23);
        btnMCauta.Name = "btnMCauta";
        btnMCauta.Size = new Size(100, 30);
        btnMCauta.Text = "Cauta";
        btnMCauta.BackColor = Color.FromArgb(31, 78, 140);
        btnMCauta.ForeColor = Color.White;
        btnMCauta.FlatStyle = FlatStyle.Flat;
        btnMCauta.UseVisualStyleBackColor = false;
        btnMCauta.Click += btnMCauta_Click;
        grpMCautare.Controls.Add(btnMCauta);
        //
        // btnMReseteaza
        //
        btnMReseteaza.Location = new Point(854, 23);
        btnMReseteaza.Name = "btnMReseteaza";
        btnMReseteaza.Size = new Size(100, 30);
        btnMReseteaza.Text = "Reseteaza";
        btnMReseteaza.UseVisualStyleBackColor = true;
        btnMReseteaza.Click += btnMReseteaza_Click;
        grpMCautare.Controls.Add(btnMReseteaza);
        //
        // lblMEtapa
        //
        lblMEtapa.AutoSize = true;
        lblMEtapa.Location = new Point(14, 32);
        lblMEtapa.Name = "lblMEtapa";
        lblMEtapa.Text = "Etapa:";
        grpMDate.Controls.Add(lblMEtapa);
        //
        // cmbMEtapa
        //
        cmbMEtapa.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbMEtapa.Location = new Point(120, 28);
        cmbMEtapa.Name = "cmbMEtapa";
        cmbMEtapa.Size = new Size(530, 25);
        grpMDate.Controls.Add(cmbMEtapa);
        //
        // lblMData
        //
        lblMData.AutoSize = true;
        lblMData.Location = new Point(675, 32);
        lblMData.Name = "lblMData";
        lblMData.Text = "Data si ora:";
        grpMDate.Controls.Add(lblMData);
        //
        // dtpMData
        //
        dtpMData.CustomFormat = "dd.MM.yyyy  HH:mm";
        dtpMData.Format = DateTimePickerFormat.Custom;
        dtpMData.Location = new Point(780, 28);
        dtpMData.Name = "dtpMData";
        dtpMData.Size = new Size(150, 25);
        dtpMData.Value = new DateTime(2000, 1, 1, 0, 0, 0, 0);
        grpMDate.Controls.Add(dtpMData);
        //
        // lblMGazda
        //
        lblMGazda.AutoSize = true;
        lblMGazda.Location = new Point(14, 66);
        lblMGazda.Name = "lblMGazda";
        lblMGazda.Text = "Gazda:";
        grpMDate.Controls.Add(lblMGazda);
        //
        // cmbMGazda
        //
        cmbMGazda.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbMGazda.Location = new Point(120, 62);
        cmbMGazda.Name = "cmbMGazda";
        cmbMGazda.Size = new Size(200, 25);
        cmbMGazda.SelectionChangeCommitted += cmbMGazda_SelectionChangeCommitted;
        grpMDate.Controls.Add(cmbMGazda);
        //
        // lblMOaspete
        //
        lblMOaspete.AutoSize = true;
        lblMOaspete.Location = new Point(345, 66);
        lblMOaspete.Name = "lblMOaspete";
        lblMOaspete.Text = "Oaspete:";
        grpMDate.Controls.Add(lblMOaspete);
        //
        // cmbMOaspete
        //
        cmbMOaspete.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbMOaspete.Location = new Point(450, 62);
        cmbMOaspete.Name = "cmbMOaspete";
        cmbMOaspete.Size = new Size(200, 25);
        grpMDate.Controls.Add(cmbMOaspete);
        //
        // lblMScor
        //
        lblMScor.AutoSize = true;
        lblMScor.Location = new Point(675, 66);
        lblMScor.Name = "lblMScor";
        lblMScor.Text = "Scor:";
        grpMDate.Controls.Add(lblMScor);
        //
        // txtMGoluriGazda
        //
        txtMGoluriGazda.Location = new Point(780, 62);
        txtMGoluriGazda.Name = "txtMGoluriGazda";
        txtMGoluriGazda.Size = new Size(45, 25);
        grpMDate.Controls.Add(txtMGoluriGazda);
        //
        // lblMLinie
        //
        lblMLinie.AutoSize = true;
        lblMLinie.Location = new Point(831, 66);
        lblMLinie.Name = "lblMLinie";
        lblMLinie.Text = "-";
        grpMDate.Controls.Add(lblMLinie);
        //
        // txtMGoluriOaspete
        //
        txtMGoluriOaspete.Location = new Point(845, 62);
        txtMGoluriOaspete.Name = "txtMGoluriOaspete";
        txtMGoluriOaspete.Size = new Size(45, 25);
        grpMDate.Controls.Add(txtMGoluriOaspete);
        //
        // lblMStadion
        //
        lblMStadion.AutoSize = true;
        lblMStadion.Location = new Point(14, 100);
        lblMStadion.Name = "lblMStadion";
        lblMStadion.Text = "Stadion:";
        grpMDate.Controls.Add(lblMStadion);
        //
        // cmbMStadion
        //
        cmbMStadion.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbMStadion.Location = new Point(120, 96);
        cmbMStadion.Name = "cmbMStadion";
        cmbMStadion.Size = new Size(200, 25);
        grpMDate.Controls.Add(cmbMStadion);
        //
        // lblMSpectatori
        //
        lblMSpectatori.AutoSize = true;
        lblMSpectatori.Location = new Point(345, 100);
        lblMSpectatori.Name = "lblMSpectatori";
        lblMSpectatori.Text = "Spectatori:";
        grpMDate.Controls.Add(lblMSpectatori);
        //
        // txtMSpectatori
        //
        txtMSpectatori.Location = new Point(450, 96);
        txtMSpectatori.Name = "txtMSpectatori";
        txtMSpectatori.Size = new Size(100, 25);
        grpMDate.Controls.Add(txtMSpectatori);
        //
        // lblMSelectat
        //
        lblMSelectat.AutoSize = true;
        lblMSelectat.Location = new Point(14, 136);
        lblMSelectat.Name = "lblMSelectat";
        lblMSelectat.Text = "Niciun meci selectat (completeaza si apasa Adauga)";
        grpMDate.Controls.Add(lblMSelectat);
        //
        // btnMAdauga
        //
        btnMAdauga.Location = new Point(560, 128);
        btnMAdauga.Name = "btnMAdauga";
        btnMAdauga.Size = new Size(90, 30);
        btnMAdauga.Text = "Adauga";
        btnMAdauga.BackColor = Color.FromArgb(31, 78, 140);
        btnMAdauga.ForeColor = Color.White;
        btnMAdauga.FlatStyle = FlatStyle.Flat;
        btnMAdauga.UseVisualStyleBackColor = false;
        btnMAdauga.Click += btnMAdauga_Click;
        grpMDate.Controls.Add(btnMAdauga);
        //
        // btnMModifica
        //
        btnMModifica.Location = new Point(658, 128);
        btnMModifica.Name = "btnMModifica";
        btnMModifica.Size = new Size(90, 30);
        btnMModifica.Text = "Modifica";
        btnMModifica.UseVisualStyleBackColor = true;
        btnMModifica.Click += btnMModifica_Click;
        grpMDate.Controls.Add(btnMModifica);
        //
        // btnMSterge
        //
        btnMSterge.Location = new Point(756, 128);
        btnMSterge.Name = "btnMSterge";
        btnMSterge.Size = new Size(90, 30);
        btnMSterge.Text = "Sterge";
        btnMSterge.BackColor = Color.FromArgb(184, 58, 58);
        btnMSterge.ForeColor = Color.White;
        btnMSterge.FlatStyle = FlatStyle.Flat;
        btnMSterge.UseVisualStyleBackColor = false;
        btnMSterge.Click += btnMSterge_Click;
        grpMDate.Controls.Add(btnMSterge);
        //
        // btnMGoleste
        //
        btnMGoleste.Location = new Point(854, 128);
        btnMGoleste.Name = "btnMGoleste";
        btnMGoleste.Size = new Size(150, 30);
        btnMGoleste.Text = "Goleste formularul";
        btnMGoleste.UseVisualStyleBackColor = true;
        btnMGoleste.Click += btnMGoleste_Click;
        grpMDate.Controls.Add(btnMGoleste);
        //
        // dgvClasament
        //
        dgvClasament.AllowUserToAddRows = false;
        dgvClasament.AllowUserToDeleteRows = false;
        dgvClasament.Dock = DockStyle.Fill;
        dgvClasament.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvClasament.BackgroundColor = Color.White;
        dgvClasament.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvClasament.MultiSelect = false;
        dgvClasament.Name = "dgvClasament";
        dgvClasament.ReadOnly = true;
        dgvClasament.RowHeadersVisible = false;
        dgvClasament.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        tabClasament.Controls.Add(dgvClasament);
        //
        // grpCInfo
        //
        grpCInfo.Dock = DockStyle.Top;
        grpCInfo.Name = "grpCInfo";
        grpCInfo.Size = new Size(1052, 72);
        grpCInfo.Text = "Clasament sezonul 2026-2027 (din vederea v_clasament_2026_2027)";
        tabClasament.Controls.Add(grpCInfo);
        //
        // lblCInfo
        //
        lblCInfo.AutoSize = true;
        lblCInfo.Location = new Point(14, 30);
        lblCInfo.Name = "lblCInfo";
        lblCInfo.Text = "3 puncte victoria, 1 punct egalul. La egalitate decide golaverajul.";
        grpCInfo.Controls.Add(lblCInfo);
        //
        // btnCReincarca
        //
        btnCReincarca.Location = new Point(854, 23);
        btnCReincarca.Name = "btnCReincarca";
        btnCReincarca.Size = new Size(100, 30);
        btnCReincarca.Text = "Reincarca";
        btnCReincarca.BackColor = Color.FromArgb(31, 78, 140);
        btnCReincarca.ForeColor = Color.White;
        btnCReincarca.FlatStyle = FlatStyle.Flat;
        btnCReincarca.UseVisualStyleBackColor = false;
        btnCReincarca.Click += btnCReincarca_Click;
        grpCInfo.Controls.Add(btnCReincarca);
        //
        // dgvMarcatori
        //
        dgvMarcatori.AllowUserToAddRows = false;
        dgvMarcatori.AllowUserToDeleteRows = false;
        dgvMarcatori.Dock = DockStyle.Fill;
        dgvMarcatori.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvMarcatori.BackgroundColor = Color.White;
        dgvMarcatori.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvMarcatori.MultiSelect = false;
        dgvMarcatori.Name = "dgvMarcatori";
        dgvMarcatori.ReadOnly = true;
        dgvMarcatori.RowHeadersVisible = false;
        dgvMarcatori.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        tabMarcatori.Controls.Add(dgvMarcatori);
        //
        // grpGCautare
        //
        grpGCautare.Dock = DockStyle.Top;
        grpGCautare.Name = "grpGCautare";
        grpGCautare.Size = new Size(1052, 72);
        grpGCautare.Text = "Filtrare marcatori";
        tabMarcatori.Controls.Add(grpGCautare);
        //
        // lblGCautSezon
        //
        lblGCautSezon.AutoSize = true;
        lblGCautSezon.Location = new Point(14, 30);
        lblGCautSezon.Name = "lblGCautSezon";
        lblGCautSezon.Text = "Sezon:";
        grpGCautare.Controls.Add(lblGCautSezon);
        //
        // cmbGCautSezon
        //
        cmbGCautSezon.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbGCautSezon.Location = new Point(64, 26);
        cmbGCautSezon.Name = "cmbGCautSezon";
        cmbGCautSezon.Size = new Size(140, 25);
        grpGCautare.Controls.Add(cmbGCautSezon);
        //
        // lblGCautEchipa
        //
        lblGCautEchipa.AutoSize = true;
        lblGCautEchipa.Location = new Point(224, 30);
        lblGCautEchipa.Name = "lblGCautEchipa";
        lblGCautEchipa.Text = "Echipa:";
        grpGCautare.Controls.Add(lblGCautEchipa);
        //
        // cmbGCautEchipa
        //
        cmbGCautEchipa.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbGCautEchipa.Location = new Point(284, 26);
        cmbGCautEchipa.Name = "cmbGCautEchipa";
        cmbGCautEchipa.Size = new Size(210, 25);
        grpGCautare.Controls.Add(cmbGCautEchipa);
        //
        // btnGCauta
        //
        btnGCauta.Location = new Point(746, 23);
        btnGCauta.Name = "btnGCauta";
        btnGCauta.Size = new Size(100, 30);
        btnGCauta.Text = "Cauta";
        btnGCauta.BackColor = Color.FromArgb(31, 78, 140);
        btnGCauta.ForeColor = Color.White;
        btnGCauta.FlatStyle = FlatStyle.Flat;
        btnGCauta.UseVisualStyleBackColor = false;
        btnGCauta.Click += btnGCauta_Click;
        grpGCautare.Controls.Add(btnGCauta);
        //
        // btnGReseteaza
        //
        btnGReseteaza.Location = new Point(854, 23);
        btnGReseteaza.Name = "btnGReseteaza";
        btnGReseteaza.Size = new Size(100, 30);
        btnGReseteaza.Text = "Reseteaza";
        btnGReseteaza.UseVisualStyleBackColor = true;
        btnGReseteaza.Click += btnGReseteaza_Click;
        grpGCautare.Controls.Add(btnGReseteaza);
        //
        // statusStrip
        //
        statusStrip.Items.AddRange(new ToolStripItem[] { lblConexiune, lblNrRezultate });
        statusStrip.Name = "statusStrip";
        //
        // lblConexiune
        //
        lblConexiune.Name = "lblConexiune";
        lblConexiune.Spring = true;
        lblConexiune.Text = "Se conecteaza...";
        lblConexiune.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblNrRezultate
        //
        lblNrRezultate.Name = "lblNrRezultate";
        lblNrRezultate.Text = "";
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1080, 680);
        Controls.Add(tabControl);
        Controls.Add(statusStrip);
        Font = new Font("Segoe UI", 9.75F);
        MinimumSize = new Size(1096, 600);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Superliga - aplicatie client (PostgreSQL)";
        Load += MainForm_Load;
        tabControl.ResumeLayout(false);
        tabJucatori.ResumeLayout(false);
        tabJucatori.PerformLayout();
        tabMeciuri.ResumeLayout(false);
        tabMeciuri.PerformLayout();
        tabClasament.ResumeLayout(false);
        tabClasament.PerformLayout();
        tabMarcatori.ResumeLayout(false);
        tabMarcatori.PerformLayout();
        grpDate.ResumeLayout(false);
        grpDate.PerformLayout();
        grpCautare.ResumeLayout(false);
        grpCautare.PerformLayout();
        grpMDate.ResumeLayout(false);
        grpMDate.PerformLayout();
        grpMCautare.ResumeLayout(false);
        grpMCautare.PerformLayout();
        grpCInfo.ResumeLayout(false);
        grpCInfo.PerformLayout();
        grpGCautare.ResumeLayout(false);
        grpGCautare.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvJucatori).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvMeciuri).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvClasament).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvMarcatori).EndInit();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TabControl tabControl;
    private TabPage tabJucatori;
    private TabPage tabMeciuri;
    private TabPage tabClasament;
    private TabPage tabMarcatori;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblConexiune;
    private ToolStripStatusLabel lblNrRezultate;
    private DataGridView dgvJucatori;
    private GroupBox grpDate;
    private GroupBox grpCautare;
    private Label lblCautNume;
    private TextBox txtCautNume;
    private Label lblCautEchipa;
    private ComboBox cmbCautEchipa;
    private Label lblCautPost;
    private ComboBox cmbCautPost;
    private Button btnCauta;
    private Button btnReseteaza;
    private Label lblNume;
    private TextBox txtNume;
    private Label lblPrenume;
    private TextBox txtPrenume;
    private Label lblDataNasterii;
    private DateTimePicker dtpDataNasterii;
    private Label lblNationalitate;
    private TextBox txtNationalitate;
    private Label lblPost;
    private ComboBox cmbPost;
    private Label lblTricou;
    private TextBox txtTricou;
    private Label lblEchipa;
    private ComboBox cmbEchipa;
    private Label lblSelectat;
    private Button btnAdauga;
    private Button btnModifica;
    private Button btnSterge;
    private Button btnGoleste;
    private DataGridView dgvMeciuri;
    private GroupBox grpMDate;
    private GroupBox grpMCautare;
    private Label lblMCautSezon;
    private ComboBox cmbMCautSezon;
    private Label lblMCautEchipa;
    private ComboBox cmbMCautEchipa;
    private Button btnMCauta;
    private Button btnMReseteaza;
    private Label lblMEtapa;
    private ComboBox cmbMEtapa;
    private Label lblMData;
    private DateTimePicker dtpMData;
    private Label lblMGazda;
    private ComboBox cmbMGazda;
    private Label lblMOaspete;
    private ComboBox cmbMOaspete;
    private Label lblMScor;
    private TextBox txtMGoluriGazda;
    private Label lblMLinie;
    private TextBox txtMGoluriOaspete;
    private Label lblMStadion;
    private ComboBox cmbMStadion;
    private Label lblMSpectatori;
    private TextBox txtMSpectatori;
    private Label lblMSelectat;
    private Button btnMAdauga;
    private Button btnMModifica;
    private Button btnMSterge;
    private Button btnMGoleste;
    private DataGridView dgvClasament;
    private GroupBox grpCInfo;
    private Label lblCInfo;
    private Button btnCReincarca;
    private DataGridView dgvMarcatori;
    private GroupBox grpGCautare;
    private Label lblGCautSezon;
    private ComboBox cmbGCautSezon;
    private Label lblGCautEchipa;
    private ComboBox cmbGCautEchipa;
    private Button btnGCauta;
    private Button btnGReseteaza;
}
