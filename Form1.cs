using System;
using System.Drawing;
using System.Windows.Forms;

public class Form1 : Form
{
    System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
    double angle = 0;
    int cx, cy;

    Image sunImg; Image bgImg;
    Image mercuryImg, venusImg, earthImg, marsImg;
    Image jupiterImg, saturnImg, uranusImg, neptuneImg;

    public Form1()
    {
        this.Text = "Сонячна система";
        this.Width = 800;
        this.Height = 800;
        this.DoubleBuffered = true;
        this.BackColor = Color.Black;

        cx = this.ClientSize.Width / 2;
        cy = this.ClientSize.Height / 2;

        // Завантаження картинок
        string path = Application.StartupPath + "\\images\\";

        try { sunImg = Image.FromFile(path + "sun.png"); } catch { sunImg = null; }
        try { bgImg = Image.FromFile(path + "bg.jpg"); } catch { bgImg = null; }
        try { mercuryImg = Image.FromFile(path + "mercury.png"); } catch { mercuryImg = null; }
        try { venusImg = Image.FromFile(path + "venus.png"); } catch { venusImg = null; }
        try { earthImg = Image.FromFile(path + "earth.png"); } catch { earthImg = null; }
        try { marsImg = Image.FromFile(path + "mars.png"); } catch { marsImg = null; }
        try { jupiterImg = Image.FromFile(path + "jupiter.png"); } catch { jupiterImg = null; }
        try { saturnImg = Image.FromFile(path + "saturn.png"); } catch { saturnImg = null; }
        try { uranusImg = Image.FromFile(path + "uranus.png"); } catch { uranusImg = null; }
        try { neptuneImg = Image.FromFile(path + "neptune.png"); } catch { neptuneImg = null; }

        timer.Interval = 16;//fps десь 60
        timer.Tick += Timer_Tick;
        timer.Start();
    }

    void Timer_Tick(object sender, EventArgs e)
    {
        angle += 0.02;
        this.Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.Clear(Color.Black);

        //фон
        if (bgImg != null)
            g.DrawImage(bgImg, 0, 0, this.ClientSize.Width, this.ClientSize.Height);
        else
            g.Clear(Color.Black);
        // Сонце
        if (sunImg != null)
            g.DrawImage(sunImg, cx - 35, cy - 35, 70, 70);
        else
            g.FillEllipse(Brushes.Yellow, cx - 25, cy - 25, 50, 50);

        // Планети
        DrawPlanet(g, 60, 0.047, 6, Color.Gray, mercuryImg);
        DrawPlanet(g, 90, 0.035, 8, Color.Orange, venusImg);
        DrawPlanet(g, 120, 0.029, 8, Color.DodgerBlue, earthImg);
        DrawPlanet(g, 160, 0.024, 6, Color.Red, marsImg);
        DrawPlanet(g, 210, 0.013, 18, Color.SandyBrown, jupiterImg);
        DrawPlanet(g, 260, 0.009, 15, Color.Goldenrod, saturnImg);
        DrawPlanet(g, 310, 0.006, 13, Color.LightBlue, uranusImg);
        DrawPlanet(g, 355, 0.004, 12, Color.Blue, neptuneImg);
    }

    void DrawPlanet(Graphics g, int orbit, double speed, int size, Color color, Image img)
    {
        // Орбіта
        Pen orbitPen = new Pen(Color.FromArgb(40, 255, 255, 255), 1);
        g.DrawEllipse(orbitPen, cx - orbit, cy - orbit, orbit * 2, orbit * 2);

        // Позиція
        double a = angle * speed * 100;
        int x = cx + (int)(orbit * Math.Cos(a));
        int y = cy + (int)(orbit * Math.Sin(a));

        // Картинка або кружечок
        if (img != null)
            g.DrawImage(img, x - size, y - size, size * 4, size * 4);
        else
            g.FillEllipse(new SolidBrush(color), x - size, y - size, size * 2, size * 2);
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        cx = this.ClientSize.Width / 2;
        cy = this.ClientSize.Height / 2;
    }

    [STAThread]
    static void Main()
    {
        Application.Run(new Form1());
    }
}