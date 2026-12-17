namespace SuperligaApp;

// Tema vizuala a aplicatiei: antet, culori, taburi, butoane si tabele.
// Nu schimba nimic din logica (interogarile raman la fel), doar aspectul.
// Se apeleaza o singura data, din constructor, dupa InitializeComponent().
public partial class MainForm
{
    // Paleta de culori: albastru inchis (antet), verde ca terenul (butoane principale),
    // auriu ca trofeul din iconita (linia de sub antet)
    private static readonly Color CuloareAntet    = Color.FromArgb(11, 31, 58);
    private static readonly Color CuloareAuriu    = Color.FromArgb(212, 160, 23);
    private static readonly Color CuloareVerde    = Color.FromArgb(30, 132, 73);
    private static readonly Color CuloareVerdeH   = Color.FromArgb(24, 106, 59);
    private static readonly Color CuloareRosu     = Color.FromArgb(192, 57, 43);
    private static readonly Color CuloareRosuH    = Color.FromArgb(160, 45, 34);
    private static readonly Color CuloareFundal   = Color.FromArgb(238, 242, 246);
    private static readonly Color CuloareText     = Color.FromArgb(31, 41, 55);
    private static readonly Color CuloareGri      = Color.FromArgb(107, 114, 128);
    private static readonly Color CuloareButon    = Color.FromArgb(229, 231, 235);
    private static readonly Color CuloareButonH   = Color.FromArgb(209, 213, 219);
    private static readonly Color CuloareTab      = Color.FromArgb(226, 232, 240);
    private static readonly Color CuloareSelectie = Color.FromArgb(220, 232, 245);
    private static readonly Color CuloareAlternat = Color.FromArgb(246, 248, 251);

    // Converteste o dimensiune gandita la 100% in pixeli reali, dupa scalarea ecranului (125%, 150% etc.)
    private int S(int valoare) => LogicalToDeviceUnits(valoare);

    private void AplicaTema()
    {
        SuspendLayout();
        BackColor = CuloareFundal;
        ClientSize = new Size(S(1080), S(750));   // putin mai inalta, pentru antet
        MinimumSize = new Size(S(1096), S(680));

        CreeazaAntet();
        StilizeazaTaburi();
        foreach (TabPage tab in tabControl.TabPages)
        {
            tab.BackColor = CuloareFundal;
            StilizeazaControale(tab);
        }
        StilizeazaBaraDeStare();
        ResumeLayout(true);
    }

    // Banda de sus: iconita, titlul aplicatiei si sezonul curent
    private void CreeazaAntet()
    {
        var antet = new Panel { Dock = DockStyle.Top, Height = S(64), BackColor = CuloareAntet };
        var linieAurie = new Panel { Dock = DockStyle.Top, Height = S(3), BackColor = CuloareAuriu };

        var sigla = new PictureBox
        {
            Size = new Size(S(48), S(48)),
            Location = new Point(S(14), S(8)),
            SizeMode = PictureBoxSizeMode.Zoom,
            Image = IncarcaSigla()
        };
        var titlu = new Label
        {
            Text = "SUPERLIGA ROMÂNIA",
            AutoSize = true,
            Location = new Point(S(70), S(6)),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 16F, FontStyle.Bold)
        };
        var subtitlu = new Label
        {
            Text = "Aplicatie client pentru baza de date superliga (PostgreSQL)",
            AutoSize = true,
            Location = new Point(S(73), S(39)),
            ForeColor = Color.FromArgb(180, 192, 210),
            Font = new Font("Segoe UI", 9F)
        };
        var sezon = new Label
        {
            Text = "Sezonul 2026-2027",
            AutoSize = true,
            ForeColor = CuloareAuriu,
            Font = new Font("Segoe UI", 11F, FontStyle.Bold)
        };
        antet.Controls.AddRange(new Control[] { sigla, titlu, subtitlu, sezon });

        // eticheta cu sezonul sta mereu in dreapta, chiar daca fereastra se mareste
        antet.Layout += (s, e) =>
            sezon.Location = new Point(antet.ClientSize.Width - sezon.Width - S(18),
                                       (antet.Height - sezon.Height) / 2);

        Controls.Add(linieAurie);
        Controls.Add(antet);
        // ordinea de andocare: antetul sus, sub el linia aurie, bara de stare jos,
        // iar taburile umplu spatiul ramas
        linieAurie.SendToBack();
        antet.SendToBack();
        statusStrip.SendToBack();
    }

    private Image IncarcaSigla()
    {
        try
        {
            string cale = Path.Combine(AppContext.BaseDirectory, "superliga.ico");
            if (File.Exists(cale))
                return new Icon(cale, 64, 64).ToBitmap();
        }
        catch { }
        return Icon?.ToBitmap();
    }

    // Taburile sunt desenate de noi: tabul activ e verde cu text alb
    private void StilizeazaTaburi()
    {
        tabControl.DrawMode = TabDrawMode.OwnerDrawFixed;
        tabControl.SizeMode = TabSizeMode.Fixed;
        tabControl.ItemSize = new Size(S(130), S(34));
        tabControl.DrawItem += (s, e) =>
        {
            bool activ = e.Index == tabControl.SelectedIndex;
            Rectangle r = tabControl.GetTabRect(e.Index);
            using var fundal = new SolidBrush(activ ? CuloareVerde : CuloareTab);
            e.Graphics.FillRectangle(fundal, r);
            using var font = new Font("Segoe UI", 10F, activ ? FontStyle.Bold : FontStyle.Regular);
            TextRenderer.DrawText(e.Graphics, tabControl.TabPages[e.Index].Text, font, r,
                                  activ ? Color.White : CuloareText,
                                  TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };
    }

    // Parcurge toate controalele dintr-un tab si le aplica stilul potrivit
    private void StilizeazaControale(Control parinte)
    {
        foreach (Control c in parinte.Controls)
        {
            if (parinte is GroupBox)
            {
                // in casete, textul revine la fontul normal (titlul casetei e ingrosat)
                bool mesaj = c == lblSelectat || c == lblMSelectat;
                c.Font = new Font("Segoe UI", 9.75F, mesaj ? FontStyle.Italic : FontStyle.Regular);
                if (c is not Button)
                    c.ForeColor = mesaj ? CuloareGri : CuloareText;
            }

            switch (c)
            {
                case GroupBox g:
                    g.BackColor = Color.White;
                    g.ForeColor = CuloareAntet;
                    g.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    break;
                case Button b:
                    StilizeazaButon(b);
                    break;
                case DataGridView d:
                    StilizeazaTabel(d);
                    break;
            }

            if (c.HasChildren)
                StilizeazaControale(c);
        }
    }

    // Butoanele: plate, fara margine. Cele albastre devin verzi, Sterge ramane rosu,
    // restul devin gri deschis
    private void StilizeazaButon(Button b)
    {
        bool principal = b.BackColor.ToArgb() == Color.FromArgb(31, 78, 140).ToArgb();
        bool stergere  = b.BackColor.ToArgb() == Color.FromArgb(184, 58, 58).ToArgb();

        b.FlatStyle = FlatStyle.Flat;
        b.FlatAppearance.BorderSize = 0;
        b.UseVisualStyleBackColor = false;
        b.Cursor = Cursors.Hand;
        b.Font = new Font("Segoe UI Semibold", 9.75F);

        if (principal)
        {
            b.BackColor = CuloareVerde;
            b.ForeColor = Color.White;
            b.FlatAppearance.MouseOverBackColor = CuloareVerdeH;
        }
        else if (stergere)
        {
            b.BackColor = CuloareRosu;
            b.ForeColor = Color.White;
            b.FlatAppearance.MouseOverBackColor = CuloareRosuH;
        }
        else
        {
            b.BackColor = CuloareButon;
            b.ForeColor = CuloareText;
            b.FlatAppearance.MouseOverBackColor = CuloareButonH;
        }
    }

    // Tabelele: cap de tabel albastru inchis, randuri alternate, linii fine
    private void StilizeazaTabel(DataGridView d)
    {
        d.BorderStyle = BorderStyle.None;
        d.BackgroundColor = Color.White;
        d.EnableHeadersVisualStyles = false;
        d.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        d.ColumnHeadersDefaultCellStyle.BackColor = CuloareAntet;
        d.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        d.ColumnHeadersDefaultCellStyle.SelectionBackColor = CuloareAntet;
        d.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
        d.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.75F);
        d.ColumnHeadersDefaultCellStyle.Padding = new Padding(6);
        d.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        d.GridColor = Color.FromArgb(229, 231, 235);
        d.DefaultCellStyle.ForeColor = CuloareText;
        d.DefaultCellStyle.SelectionBackColor = CuloareSelectie;
        d.DefaultCellStyle.SelectionForeColor = CuloareText;
        d.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
        d.AlternatingRowsDefaultCellStyle.BackColor = CuloareAlternat;
        d.RowTemplate.Height = S(28);
    }

    // Bara de jos: albastru inchis cu text alb
    private void StilizeazaBaraDeStare()
    {
        statusStrip.Renderer = new RendererBaraStare();
        statusStrip.BackColor = CuloareAntet;
        statusStrip.SizingGrip = false;
        foreach (ToolStripItem item in statusStrip.Items)
            item.ForeColor = Color.White;
    }

    // Deseneaza fundalul barei de stare cu o singura culoare (fara gradient)
    private class RendererBaraStare : ToolStripProfessionalRenderer
    {
        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            using var pensula = new SolidBrush(e.ToolStrip.BackColor);
            e.Graphics.FillRectangle(pensula, e.AffectedBounds);
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e) { }
    }
}
