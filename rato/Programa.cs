// =====================================================================
//  Ho salt - personagens no rato  (estilo Bonzi Buddy)
//  Companheiros transparentes que seguem o cursor e falam.
//  HTML->nao: e uma app WinForms do .NET Framework 4.8 (GDI+, sem
//  dependencias externas). Compilar com build.ps1.
// =====================================================================
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

namespace HoSaltRato
{
    static class Cfg
    {
        public const string Titulo = "Ho salt - personagens no rato";
        public const string Site = "https://hosalt.vercel.app/";
        public const string Canal = "https://www.youtube.com/@ho_salt";
        public const string RunKey = "HoSaltPersonagensRato";
        public const string MutexNome = "HoSaltPersonagensRato_InstanciaUnica";
    }

    static class Win32
    {
        public const int GWL_EXSTYLE = -20;
        public const int WS_EX_LAYERED = 0x00080000;
        public const int WS_EX_TRANSPARENT = 0x00000020;
        public const int WS_EX_TOOLWINDOW = 0x00000080;
        public const int WS_EX_NOACTIVATE = 0x08000000;
        public const int ULW_ALPHA = 2;
        public const int WM_LBUTTONDOWN = 0x0201;
        public const int WH_MOUSE_LL = 14;

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT { public int x; public int y; }

        [StructLayout(LayoutKind.Sequential)]
        public struct SIZE { public int cx; public int cy; }

        [StructLayout(LayoutKind.Sequential)]
        public struct BLENDFUNCTION
        {
            public byte BlendOp;
            public byte BlendFlags;
            public byte SourceConstantAlpha;
            public byte AlphaFormat;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MSLLHOOKSTRUCT
        {
            public POINT pt;
            public int mouseData;
            public int flags;
            public int time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct BITMAPINFOHEADER
        {
            public int biSize;
            public int biWidth;
            public int biHeight;
            public short biPlanes;
            public short biBitCount;
            public int biCompression;
            public int biSizeImage;
            public int biXPelsPerMeter;
            public int biYPelsPerMeter;
            public int biClrUsed;
            public int biClrImportant;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct BITMAPINFO
        {
            public BITMAPINFOHEADER bmiHeader;
            public int bmiColors;
        }

        [DllImport("user32.dll")] public static extern IntPtr GetDC(IntPtr hWnd);
        [DllImport("user32.dll")] public static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);
        [DllImport("gdi32.dll")] public static extern IntPtr CreateCompatibleDC(IntPtr hdc);
        [DllImport("gdi32.dll")] public static extern bool DeleteDC(IntPtr hdc);
        [DllImport("gdi32.dll")] public static extern IntPtr SelectObject(IntPtr hdc, IntPtr obj);
        [DllImport("gdi32.dll")] public static extern bool DeleteObject(IntPtr obj);
        [DllImport("gdi32.dll")]
        public static extern IntPtr CreateDIBSection(IntPtr hdc, ref BITMAPINFO pbmi, uint usage, out IntPtr bits, IntPtr hSection, uint offset);
        [DllImport("user32.dll")]
        public static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr hdcDst, ref POINT pptDst, ref SIZE psize, IntPtr hdcSrc, ref POINT pptSrc, int crKey, ref BLENDFUNCTION pblend, int dwFlags);
        [DllImport("kernel32.dll", EntryPoint = "RtlMoveMemory")]
        public static extern void CopiarMemoria(IntPtr destino, IntPtr origem, uint bytes);
        [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
        [DllImport("user32.dll")]
        public static extern IntPtr SetWindowsHookEx(int idHook, HookProc lpfn, IntPtr hMod, uint dwThreadId);
        [DllImport("user32.dll")] public static extern bool UnhookWindowsHookEx(IntPtr hhk);
        [DllImport("user32.dll")]
        public static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern IntPtr GetModuleHandle(string nome);
        [DllImport("user32.dll")] public static extern bool DestroyIcon(IntPtr hIcon);

        public delegate IntPtr HookProc(int nCode, IntPtr wParam, IntPtr lParam);
    }

    class Personagem
    {
        public string Nome = "";
        public string[] Falas = new string[0];
        public Color Corpo = Color.Gray;
        public Color Detalhe = Color.White;
        public int Tipo;            // 0 gato, 1 ho salt, 2 colher, 3 pão, 4 metade, 5 sphynx, 6 riscas
        public float X, Y, Vx, Vy;
        public float Fase;
        public Bitmap Sprite;          // sprite pré-renderizado (poupa CPU)
        public float SpriteEscala;
    }

    static class Desenho
    {
        public static readonly Color Tinta = Color.FromArgb(30, 41, 59);

        public static Color Cor(int r, int g, int b) { return Color.FromArgb(r, g, b); }

        public static GraphicsPath Arredondado(RectangleF r, float raio)
        {
            float d = raio * 2f;
            GraphicsPath p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        public static void Sombra(Graphics g, float cx, float cy, float s)
        {
            using (SolidBrush b = new SolidBrush(Color.FromArgb(46, 15, 23, 42)))
                g.FillEllipse(b, cx - s * 0.38f, cy + s * 0.36f, s * 0.76f, s * 0.16f);
        }

        // Desenha o personagem uma vez para um bitmap; nos frames seguintes só se
        // copia a imagem (é isto que mantém o consumo de CPU baixo).
        public static Bitmap GerarSprite(Personagem p, float s)
        {
            int w = (int)Math.Ceiling(1.9f * s);
            int h = (int)Math.Ceiling(1.7f * s);
            Bitmap bmp = new Bitmap(Math.Max(8, w), Math.Max(8, h), PixelFormat.Format32bppPArgb);
            float antigoX = p.X, antigoY = p.Y;
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                p.X = bmp.Width * 0.40f;
                p.Y = bmp.Height * 0.66f;
                Sombra(g, p.X, p.Y, s);
                Criatura(g, p, s, 0f);
            }
            p.X = antigoX;
            p.Y = antigoY;
            return bmp;
        }

        public static void Criatura(Graphics g, Personagem p, float s, float bob)        {
            float cx = p.X;
            float cy = p.Y + bob;
            float esp = Math.Max(1.5f, s * 0.026f);
            using (Pen contorno = new Pen(Tinta, esp))
            using (SolidBrush corpo = new SolidBrush(p.Corpo))
            using (SolidBrush detalhe = new SolidBrush(p.Detalhe))
            {
                contorno.LineJoin = LineJoin.Round;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                if (p.Tipo == 1) { HoSalt(g, cx, cy, s, contorno, corpo, detalhe); return; }
                if (p.Tipo == 2) { Colher(g, cx, cy, s, contorno, corpo, detalhe); return; }
                Gato(g, p, cx, cy, s, contorno, corpo, detalhe);
            }
        }

        // ---------- gato ----------
        static void Gato(Graphics g, Personagem p, float cx, float cy, float s, Pen contorno, SolidBrush corpo, SolidBrush detalhe)
        {
            float w = s, h = s;

            // cauda
            using (Pen rabo = new Pen(p.Corpo, s * 0.085f))
            {
                rabo.StartCap = LineCap.Round;
                rabo.EndCap = LineCap.Round;
                g.DrawArc(rabo, cx + w * 0.02f, cy - h * 0.04f, w * 0.60f, h * 0.48f, -75, 200);
            }

            // corpo
            RectangleF rc = new RectangleF(cx - w * 0.30f, cy + h * 0.02f, w * 0.60f, h * 0.40f);
            if (p.Tipo == 3)
            {
                RectangleF pao = new RectangleF(cx - w * 0.35f, cy + h * 0.01f, w * 0.70f, h * 0.41f);
                using (GraphicsPath gp = Arredondado(pao, s * 0.11f))
                {
                    g.FillPath(corpo, gp);
                    g.DrawPath(contorno, gp);
                }
            }
            else
            {
                g.FillEllipse(corpo, rc);
                g.DrawEllipse(contorno, rc);
                // patas
                g.FillEllipse(corpo, cx - w * 0.26f, cy + h * 0.30f, w * 0.20f, h * 0.12f);
                g.FillEllipse(corpo, cx + w * 0.06f, cy + h * 0.30f, w * 0.20f, h * 0.12f);
            }

            // cabeça
            float hx = cx, hy = cy - h * 0.16f, hr = w * 0.265f;

            // orelhas
            float abertura = (p.Tipo == 5) ? 1.25f : 1f;   // sphynx tem orelhas maiores
            PointF[] oe = { new PointF(hx - hr * 0.92f, hy - hr * 0.40f), new PointF(hx - hr * 0.34f * abertura, hy - hr * 1.24f), new PointF(hx - hr * 0.08f, hy - hr * 0.34f) };
            PointF[] od = { new PointF(hx + hr * 0.92f, hy - hr * 0.40f), new PointF(hx + hr * 0.34f * abertura, hy - hr * 1.24f), new PointF(hx + hr * 0.08f, hy - hr * 0.34f) };
            g.FillPolygon(corpo, oe); g.DrawPolygon(contorno, oe);
            g.FillPolygon(corpo, od); g.DrawPolygon(contorno, od);

            RectangleF cabeca = new RectangleF(hx - hr, hy - hr, hr * 2, hr * 2);

            if (p.Tipo == 4)
            {
                using (SolidBrush escuro = new SolidBrush(Cor(24, 32, 44)))
                    g.FillEllipse(escuro, cabeca);
                Region antigo = g.Clip;
                g.SetClip(new RectangleF(hx, hy - hr - 2, hr + 2, hr * 2 + 4));
                using (SolidBrush claro = new SolidBrush(Cor(240, 244, 248)))
                    g.FillEllipse(claro, cabeca);
                g.Clip = antigo;
                g.DrawEllipse(contorno, cabeca);
            }
            else
            {
                g.FillEllipse(p.Tipo == 6 ? corpo : corpo, cabeca);
                g.DrawEllipse(contorno, cabeca);
            }

            // riscas
            if (p.Tipo == 6)
            {
                using (Pen risca = new Pen(Cor(71, 85, 105), Math.Max(1.4f, s * 0.022f)))
                {
                    g.DrawArc(risca, hx - hr * 0.8f, hy - hr * 0.9f, hr * 1.6f, hr * 1.2f, 200, 140);
                    g.DrawArc(risca, hx - hr * 0.5f, hy - hr * 0.2f, hr * 1.0f, hr * 0.8f, 210, 120);
                }
            }

            // rugas do sphynx
            if (p.Tipo == 5)
            {
                using (Pen ruga = new Pen(Cor(214, 128, 160), Math.Max(1f, s * 0.016f)))
                {
                    g.DrawArc(ruga, hx - hr * 0.45f, hy - hr * 0.55f, hr * 0.9f, hr * 0.5f, 200, 140);
                    g.DrawArc(ruga, hx - hr * 0.35f, hy + hr * 0.5f, hr * 0.7f, hr * 0.4f, 200, 140);
                }
            }

            Olhos(g, hx, hy + hr * 0.02f, hr, p.Tipo == 5);
            Nariz(g, hx, hy + hr * 0.36f, hr);
            Boca(g, hx, hy + hr * 0.52f, hr, contorno);

            // bigodes
            if (p.Tipo != 5)
            {
                using (Pen bigode = new Pen(Color.FromArgb(150, 71, 85, 105), Math.Max(1f, s * 0.014f)))
                {
                    bigode.StartCap = LineCap.Round;
                    bigode.EndCap = LineCap.Round;
                    g.DrawLine(bigode, hx - hr * 0.45f, hy + hr * 0.42f, hx - hr * 1.10f, hy + hr * 0.30f);
                    g.DrawLine(bigode, hx - hr * 0.45f, hy + hr * 0.58f, hx - hr * 1.10f, hy + hr * 0.62f);
                    g.DrawLine(bigode, hx + hr * 0.45f, hy + hr * 0.42f, hx + hr * 1.10f, hy + hr * 0.30f);
                    g.DrawLine(bigode, hx + hr * 0.45f, hy + hr * 0.58f, hx + hr * 1.10f, hy + hr * 0.62f);
                }
            }
        }

        // ---------- Ho salt ----------
        static void HoSalt(Graphics g, float cx, float cy, float s, Pen contorno, SolidBrush corpo, SolidBrush detalhe)
        {
            float w = s, h = s;

            RectangleF tronco = new RectangleF(cx - w * 0.25f, cy + h * 0.04f, w * 0.50f, h * 0.36f);
            using (GraphicsPath gp = Arredondado(tronco, s * 0.10f))
            {
                g.FillPath(corpo, gp);
                g.DrawPath(contorno, gp);
            }

            // gola azul da camisola de pescador
            PointF[] gola = { new PointF(cx - w * 0.13f, cy + h * 0.04f), new PointF(cx + w * 0.13f, cy + h * 0.04f), new PointF(cx, cy + h * 0.16f) };
            g.FillPolygon(detalhe, gola);

            // pescoço
            using (SolidBrush pele = new SolidBrush(Cor(226, 232, 240)))
                g.FillRectangle(pele, cx - w * 0.055f, cy - h * 0.13f, w * 0.11f, h * 0.20f);

            // cabeça hexagonal de cristal de sal
            float hr = w * 0.27f;
            float hy = cy - h * 0.20f;
            PointF[] hex = new PointF[6];
            for (int i = 0; i < 6; i++)
            {
                double a = Math.PI / 180.0 * (60 * i - 90);
                hex[i] = new PointF(cx + (float)Math.Cos(a) * hr, hy + (float)Math.Sin(a) * hr);
            }
            using (SolidBrush sal = new SolidBrush(Color.White))
            {
                g.FillPolygon(sal, hex);
                g.DrawPolygon(contorno, hex);
            }

            // facetas
            using (Pen faceta = new Pen(Cor(203, 213, 225), Math.Max(1f, s * 0.018f)))
            {
                g.DrawLine(faceta, cx, hy - hr, cx, hy - hr * 0.45f);
                g.DrawLine(faceta, cx, hy - hr * 0.45f, cx + hr * 0.80f, hy - hr * 0.10f);
                g.DrawLine(faceta, cx, hy - hr * 0.45f, cx - hr * 0.80f, hy - hr * 0.10f);
            }

            Olhos(g, cx, hy - hr * 0.05f, hr * 0.85f, false);
            using (Pen boca = new Pen(Tinta, Math.Max(1.4f, s * 0.024f)))
            {
                boca.StartCap = LineCap.Round;
                boca.EndCap = LineCap.Round;
                g.DrawArc(boca, cx - hr * 0.22f, hy + hr * 0.28f, hr * 0.44f, hr * 0.26f, 20, 140);
            }
        }

        // ---------- colher ----------
        static void Colher(Graphics g, float cx, float cy, float s, Pen contorno, SolidBrush corpo, SolidBrush detalhe)
        {
            float w = s, h = s;

            RectangleF cabo = new RectangleF(cx - w * 0.052f, cy + h * 0.02f, w * 0.104f, h * 0.42f);
            using (GraphicsPath gc = Arredondado(cabo, w * 0.052f))
            {
                using (SolidBrush metal = new SolidBrush(Cor(148, 163, 184)))
                {
                    g.FillPath(metal, gc);
                    g.DrawPath(contorno, gc);
                }
            }

            RectangleF concha = new RectangleF(cx - w * 0.205f, cy - h * 0.36f, w * 0.41f, h * 0.46f);
            using (SolidBrush metal = new SolidBrush(Cor(203, 213, 225)))
            {
                g.FillEllipse(metal, concha);
                g.DrawEllipse(contorno, concha);
            }

            RectangleF dentro = new RectangleF(concha.X + w * 0.055f, concha.Y + h * 0.05f, concha.Width - w * 0.11f, concha.Height - h * 0.10f);
            using (SolidBrush fundo = new SolidBrush(Cor(226, 232, 240)))
                g.FillEllipse(fundo, dentro);

            // olhos de contas
            float r = w * 0.050f;
            using (SolidBrush preto = new SolidBrush(Tinta))
            {
                g.FillEllipse(preto, cx - w * 0.105f - r, cy - h * 0.20f - r, r * 2, r * 2);
                g.FillEllipse(preto, cx + w * 0.105f - r, cy - h * 0.20f - r, r * 2, r * 2);
            }

            // boca neutra
            using (Pen boca = new Pen(Tinta, Math.Max(1.4f, s * 0.022f)))
            {
                boca.StartCap = LineCap.Round;
                boca.EndCap = LineCap.Round;
                g.DrawLine(boca, cx - w * 0.085f, cy - h * 0.045f, cx + w * 0.085f, cy - h * 0.045f);
            }

            // brilho
            using (Pen brilho = new Pen(Color.FromArgb(220, 255, 255, 255), Math.Max(1.5f, s * 0.03f)))
            {
                brilho.StartCap = LineCap.Round;
                brilho.EndCap = LineCap.Round;
                g.DrawArc(brilho, concha.X + w * 0.07f, concha.Y + h * 0.05f, concha.Width * 0.55f, concha.Height * 0.55f, 200, 70);
            }
        }

        static void Olhos(Graphics g, float hx, float hy, float hr, bool grande)
        {
            float r = hr * (grande ? 0.30f : 0.24f);
            float dx = hr * 0.40f;
            using (SolidBrush branco = new SolidBrush(Color.White))
            using (SolidBrush escuro = new SolidBrush(Tinta))
            {
                g.FillEllipse(branco, hx - dx - r, hy - r * 1.1f, r * 2f, r * 2.2f);
                g.FillEllipse(branco, hx + dx - r, hy - r * 1.1f, r * 2f, r * 2.2f);
                g.FillEllipse(escuro, hx - dx - r * 0.42f, hy - r * 0.55f, r * 0.86f, r * 1.25f);
                g.FillEllipse(escuro, hx + dx - r * 0.42f, hy - r * 0.55f, r * 0.86f, r * 1.25f);
            }
        }

        static void Nariz(Graphics g, float hx, float hy, float hr)
        {
            PointF[] n = { new PointF(hx - hr * 0.13f, hy), new PointF(hx + hr * 0.13f, hy), new PointF(hx, hy + hr * 0.13f) };
            using (SolidBrush cor = new SolidBrush(Cor(244, 114, 140)))
                g.FillPolygon(cor, n);
        }

        static void Boca(Graphics g, float hx, float hy, float hr, Pen contorno)
        {
            using (Pen b = new Pen(Tinta, Math.Max(1.3f, hr * 0.075f)))
            {
                b.StartCap = LineCap.Round;
                b.EndCap = LineCap.Round;
                g.DrawArc(b, hx - hr * 0.24f, hy - hr * 0.10f, hr * 0.24f, hr * 0.22f, 0, 150);
                g.DrawArc(b, hx, hy - hr * 0.10f, hr * 0.24f, hr * 0.22f, 30, 150);
            }
        }

        // ---------- balão de fala ----------
        public static void Balao(Graphics g, string nome, Color cor, string texto, float cx, float cy, float s,
                                 Font fNome, Font fTexto, float escala, Rectangle limite)
        {
            float maxLarg = 270f * escala;
            SizeF ms = g.MeasureString(texto, fTexto, (int)maxLarg);
            float pad = 9f * escala;
            float larg = Math.Max(ms.Width, g.MeasureString(nome, fNome).Width) + pad * 2f;
            float alt = ms.Height + pad * 2f + fNome.Height + 3f * escala;

            float x = cx - larg / 2f;
            float y = cy - s * 0.62f - alt - 12f * escala;

            if (x < limite.Left + 8) x = limite.Left + 8;
            if (x + larg > limite.Right - 8) x = limite.Right - 8 - larg;
            if (y < limite.Top + 8) y = limite.Top + 8;

            RectangleF r = new RectangleF(x, y, larg, alt);
            float bicoX = Math.Max(x + 16 * escala, Math.Min(x + larg - 16 * escala, cx));

            using (SolidBrush branco = new SolidBrush(Color.FromArgb(250, 255, 255, 255)))
            using (Pen borda = new Pen(Cor(30, 41, 59), Math.Max(1.3f, 1.6f * escala)))
            using (GraphicsPath p = Arredondado(r, 10f * escala))
            {
                PointF[] cauda = { new PointF(bicoX - 8f * escala, y + alt - 2f), new PointF(bicoX + 8f * escala, y + alt - 2f), new PointF(bicoX, y + alt + 11f * escala) };
                g.FillPolygon(branco, cauda);
                g.FillPath(branco, p);
                g.DrawPath(borda, p);
                g.DrawLine(borda, cauda[0], cauda[2]);
                g.DrawLine(borda, cauda[1], cauda[2]);

                using (SolidBrush cn = new SolidBrush(cor))
                    g.DrawString(nome, fNome, cn, x + pad, y + pad);
                using (SolidBrush ct = new SolidBrush(Cor(30, 41, 59)))
                    g.DrawString(texto, fTexto, ct, new RectangleF(x + pad, y + pad + fNome.Height + 3f * escala, larg - pad * 2f, alt - pad * 2f - fNome.Height));
            }
        }
    }

    class Companheiro : Form
    {
        Stopwatch relogio = Stopwatch.StartNew();
        System.Windows.Forms.Timer pulsar;
        List<Personagem> bichos = new List<Personagem>();
        List<Personagem> ativos;

        Bitmap lienzo;
        Graphics gfx;
        IntPtr dibBits = IntPtr.Zero, dibDc = IntPtr.Zero, dibBmp = IntPtr.Zero;
        int ancho, alto;

        float escala = 1f;
        Font fNome, fTexto;

        Personagem boca;
        string bocaTexto = "";
        float bocaFim;
        float proximaFala = 5f;

        NotifyIcon icone;
        ToolStripMenuItem menuIniciar;
        ToolStripMenuItem menuTodos;
        List<ToolStripMenuItem> menusPersonagens = new List<ToolStripMenuItem>();

        static Win32.HookProc procedimentoHook;
        IntPtr gancho = IntPtr.Zero;
        static Companheiro instancia;
        int ultimoClique = -10000;
        Point ultimoPonto = Point.Empty;
        Point ultimoCursorPos = new Point(int.MinValue, int.MinValue);
        float ultimoMovimentoT = -10f;
        bool forcarDesenho = true;

        // diagnóstico (--diag ficheiro segundos)
        public string DiagFicheiro;
        public float DiagFim = -1f;
        int diagTicks, diagDesenhos;
        int dMoveu, dDesl, dFala, dForca, dAtiv;
        double msDesenho, msApresentar;

        static readonly string[] Dicas =
        {
            "Bebe um pouco de água.",
            "Regra 20-20-20: olha 20 segundos para longe do ecrã.",
            "Estica as costas e os ombros durante 10 segundos.",
            "Já fizeste commit hoje? O git push também é carinho.",
            "Pausa de 5 minutos. Os olhos agradecem.",
            "Poupa o trabalho: Ctrl+S é um bom amigo.",
            "Já viste os curtas novos do canal?"
        };

        public Companheiro()
        {
            instancia = this;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            TopMost = true;
            StartPosition = FormStartPosition.Manual;
            AutoScaleMode = AutoScaleMode.None;
            Rectangle v = SystemInformation.VirtualScreen;
            ancho = Math.Min(v.Width, (int)(700f * escala));
            alto = Math.Min(v.Height, (int)(520f * escala));
            Bounds = new Rectangle(v.Left, v.Top, ancho, alto);
            Text = Cfg.Titulo;

            CriarElenco();
            ativos = bichos;
            CriarFontes();

            pulsar = new System.Windows.Forms.Timer();
            pulsar.Interval = 40;
            pulsar.Tick += Pulsar_Tick;
            pulsar.Start();

            CriarIcone();
            InstalarGancho();
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= Win32.WS_EX_LAYERED | Win32.WS_EX_TRANSPARENT | Win32.WS_EX_TOOLWINDOW | Win32.WS_EX_NOACTIVATE;
                return cp;
            }
        }

        // ---------------- elenco ----------------
        void CriarElenco()
        {
            bichos.Add(new Personagem
            {
                Nome = "Ho salt",
                Tipo = 1,
                Corpo = Desenho.Cor(30, 41, 59),
                Detalhe = Desenho.Cor(56, 189, 248),
                Falas = new string[] {
                    "Sou o Ho salt: cabeça de cristal de sal, gatos por todo o lado.",
                    "Não corras com a colher. A sério.",
                    "Os gatos fugiram outra vez.",
                    "Novo curta no canal @ho_salt!",
                    "Esta colher vai partir a loiça toda."
                }
            });
            bichos.Add(new Personagem
            {
                Nome = "Curry",
                Tipo = 0,
                Corpo = Desenho.Cor(246, 173, 85),
                Detalhe = Desenho.Cor(255, 224, 178),
                Falas = new string[] {
                    "Miau! Sou o Curry, chego sempre primeiro.",
                    "Cheira a curry? Sou eu.",
                    "Vamos dançar?",
                    "Tenho fome. Sempre."
                }
            });
            bichos.Add(new Personagem
            {
                Nome = "Sig",
                Tipo = 0,
                Corpo = Desenho.Cor(160, 174, 192),
                Detalhe = Desenho.Cor(226, 232, 240),
                Falas = new string[] {
                    "Sou o Sig. Observo tudo em silêncio.",
                    "Miau baixinho.",
                    "Prefiro o canto do sofá."
                }
            });
            bichos.Add(new Personagem
            {
                Nome = "Amogus",
                Tipo = 0,
                Corpo = Desenho.Cor(113, 128, 150),
                Detalhe = Desenho.Cor(203, 213, 225),
                Falas = new string[] {
                    "Sou o Amogus. Não sou suspeito.",
                    "Dança em grupo? Conte comigo.",
                    "A Maya dança melhor do que eu."
                }
            });
            bichos.Add(new Personagem
            {
                Nome = "Salgu",
                Tipo = 5,
                Corpo = Desenho.Cor(246, 135, 179),
                Detalhe = Desenho.Cor(251, 207, 232),
                Falas = new string[] {
                    "Salgu quer dizer alperce em coreano.",
                    "Sem pelo, mas com muito frio.",
                    "Traz o teclado: vou escrever por ti."
                }
            });
            bichos.Add(new Personagem
            {
                Nome = "Loaf",
                Tipo = 3,
                Corpo = Desenho.Cor(214, 158, 46),
                Detalhe = Desenho.Cor(246, 224, 168),
                Falas = new string[] {
                    "Vou transformar-me em pão de forma.",
                    "Zzz... acorda-me quando houver atum.",
                    "Pão. É isso."
                }
            });
            bichos.Add(new Personagem
            {
                Nome = "Half",
                Tipo = 4,
                Corpo = Desenho.Cor(26, 32, 44),
                Detalhe = Desenho.Cor(240, 244, 248),
                Falas = new string[] {
                    "Metade preto, metade branco, metade sério.",
                    "Já usei a colher. Não recomendo.",
                    "Sou a Half. Literalmente."
                }
            });
            bichos.Add(new Personagem
            {
                Nome = "Maya",
                Tipo = 0,
                Corpo = Desenho.Cor(226, 232, 240),
                Detalhe = Desenho.Cor(255, 255, 255),
                Falas = new string[] {
                    "Sou a Maya. Gosto de dançar em grupo.",
                    "Miau com estilo.",
                    "O Amogus desafina."
                }
            });
            bichos.Add(new Personagem
            {
                Nome = "Spoon",
                Tipo = 2,
                Corpo = Desenho.Cor(203, 213, 225),
                Detalhe = Desenho.Cor(226, 232, 240),
                Falas = new string[] {
                    "Tlim! Ouviu-se um prato a partir.",
                    "Salto. Parto. Faço música.",
                    "Sou uma colher. Não sou um gato.",
                    "Rush E, versão colher.",
                    "O Ho salt tem medo de mim."
                }
            });

            float t = 0f;
            foreach (Personagem p in bichos) { p.Fase = t; t += 0.9f; }
        }

        void CriarFontes()
        {
            if (fNome != null) fNome.Dispose();
            if (fTexto != null) fTexto.Dispose();
            fNome = new Font("Segoe UI", 12f * escala, FontStyle.Bold, GraphicsUnit.Pixel);
            fTexto = new Font("Segoe UI", 13f * escala, FontStyle.Regular, GraphicsUnit.Pixel);
        }

        // ---------------- superfície em camadas ----------------
        void PrepararSuperficie()
        {
            // libertar a superfície anterior, se existir
            if (gfx != null) { gfx.Dispose(); gfx = null; }
            if (lienzo != null) { lienzo.Dispose(); lienzo = null; }
            if (dibBmp != IntPtr.Zero) { Win32.DeleteObject(dibBmp); dibBmp = IntPtr.Zero; }
            if (dibDc != IntPtr.Zero) { Win32.DeleteDC(dibDc); dibDc = IntPtr.Zero; }

            ancho = Math.Max(1, Width);
            alto = Math.Max(1, Height);
            lienzo = new Bitmap(ancho, alto, PixelFormat.Format32bppPArgb);
            gfx = Graphics.FromImage(lienzo);
            gfx.SmoothingMode = SmoothingMode.AntiAlias;
            gfx.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
            gfx.InterpolationMode = InterpolationMode.HighQualityBicubic;

            IntPtr hdc = Win32.GetDC(IntPtr.Zero);
            Win32.BITMAPINFO bmi = new Win32.BITMAPINFO();
            bmi.bmiHeader.biSize = Marshal.SizeOf(typeof(Win32.BITMAPINFOHEADER));
            bmi.bmiHeader.biWidth = ancho;
            bmi.bmiHeader.biHeight = -alto;
            bmi.bmiHeader.biPlanes = 1;
            bmi.bmiHeader.biBitCount = 32;
            bmi.bmiHeader.biCompression = 0;
            dibBmp = Win32.CreateDIBSection(hdc, ref bmi, 0, out dibBits, IntPtr.Zero, 0);
            Win32.ReleaseDC(IntPtr.Zero, hdc);
            dibDc = Win32.CreateCompatibleDC(IntPtr.Zero);
            Win32.SelectObject(dibDc, dibBmp);
        }

        void Apresentar()
        {
            if (lienzo == null) return;
            BitmapData bd = lienzo.LockBits(new Rectangle(0, 0, ancho, alto), ImageLockMode.ReadOnly, PixelFormat.Format32bppPArgb);
            try
            {
                if (bd.Stride == ancho * 4)
                {
                    Win32.CopiarMemoria(dibBits, bd.Scan0, (uint)(ancho * 4 * alto));
                }
                else
                {
                    int linha = Math.Min(bd.Stride, ancho * 4);
                    for (int y = 0; y < alto; y++)
                    {
                        IntPtr origem = new IntPtr(bd.Scan0.ToInt64() + (long)y * bd.Stride);
                        IntPtr destino = new IntPtr(dibBits.ToInt64() + (long)y * ancho * 4);
                        Win32.CopiarMemoria(destino, origem, (uint)linha);
                    }
                }
            }
            finally
            {
                lienzo.UnlockBits(bd);
            }

            Win32.POINT dst = new Win32.POINT();
            dst.x = Bounds.Left;
            dst.y = Bounds.Top;
            Win32.SIZE tam = new Win32.SIZE();
            tam.cx = ancho;
            tam.cy = alto;
            Win32.POINT src = new Win32.POINT();
            Win32.BLENDFUNCTION bf = new Win32.BLENDFUNCTION();
            bf.BlendOp = 0;
            bf.BlendFlags = 0;
            bf.SourceConstantAlpha = 255;
            bf.AlphaFormat = 1;
            Win32.UpdateLayeredWindow(Handle, IntPtr.Zero, ref dst, ref tam, dibDc, ref src, 0, ref bf, Win32.ULW_ALPHA);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            PrepararSuperficie();
            Apresentar();
        }

        protected override void OnPaintBackground(PaintEventArgs e) { }

        // ---------------- animação ----------------
        void Pulsar_Tick(object sender, EventArgs e)
        {
            if (!Visible) return;
            try
            {
                float t = (float)relogio.Elapsed.TotalSeconds;
                diagTicks++;
                if (DiagFicheiro != null && DiagFim >= 0f && t > DiagFim)
                {
                    try { System.IO.File.WriteAllText(DiagFicheiro, diagTicks + " " + diagDesenhos + " " + t.ToString("0.00") + " moveu=" + dMoveu + " desl=" + dDesl + " fala=" + dFala + " forca=" + dForca + " ativ=" + dAtiv + " msDesenho=" + msDesenho.ToString("0") + " msApresentar=" + msApresentar.ToString("0")); }
                    catch (Exception) { }
                    DiagFim = -1f;
                    Close();
                    return;
                }
                Point mp = Cursor.Position;
                float mx = mp.X - Bounds.Left;
                float my = mp.Y - Bounds.Top;

                // manter a janela pequena centrada no cursor (poupa CPU)
                Rectangle area = SystemInformation.VirtualScreen;
                int ox = (int)(mp.X - ancho * 0.42f);
                int oy = (int)(mp.Y - alto * 0.38f);
                if (ox < area.Left) ox = area.Left;
                if (oy < area.Top) oy = area.Top;
                if (ox + ancho > area.Right) ox = area.Right - ancho;
                if (oy + alto > area.Bottom) oy = area.Bottom - alto;
                if (ox != Bounds.Left || oy != Bounds.Top)
                {
                    int dxw = ox - Bounds.Left;
                    int dyw = oy - Bounds.Top;
                    Bounds = new Rectangle(ox, oy, ancho, alto);
                    foreach (Personagem b in bichos) { b.X -= dxw; b.Y -= dyw; }
                    mx = mp.X - ox;
                    my = mp.Y - oy;
                    forcarDesenho = true;
                }

                bool moveu = (Math.Abs(mp.X - ultimoCursorPos.X) > 2 || Math.Abs(mp.Y - ultimoCursorPos.Y) > 2);
                ultimoCursorPos = mp;
                if (moveu) { dMoveu++; ultimoMovimentoT = t; }

                int n = ativos.Count;
                float baseDist = 74f * escala;
                float maiorDeslocamento = 0f;
                for (int i = 0; i < n; i++)
                {
                    Personagem p = ativos[i];
                    float antesX = p.X, antesY = p.Y;
                    double ang = (90.0 + (i - (n - 1) / 2.0) * 15.0) * Math.PI / 180.0;
                    float dist = baseDist + (i % 3) * 9f * escala;
                    float tx = mx + (float)Math.Cos(ang) * dist;
                    float ty = my + (float)Math.Sin(ang) * dist * 1.10f;

                    p.Vx += (tx - p.X) * 0.085f;
                    p.Vy += (ty - p.Y) * 0.085f;
                    p.Vx *= 0.82f;
                    p.Vy *= 0.82f;
                    p.X += p.Vx;
                    p.Y += p.Vy;

                    float margem = 46f * escala;
                    if (p.X < margem) p.X = margem;
                    if (p.X > ancho - margem) p.X = ancho - margem;
                    if (p.Y < margem) p.Y = margem;
                    if (p.Y > alto - margem) p.Y = alto - margem;

                    float d = Math.Abs(p.X - antesX) + Math.Abs(p.Y - antesY);
                    if (d > maiorDeslocamento) maiorDeslocamento = d;
                }

                // fala automática
                if (t > proximaFala && (boca == null || t > bocaFim))
                {
                    FalarAleatorio();
                    proximaFala = t + 14f + (float)(new Random().NextDouble() * 10.0);
                }

                bool falando = (boca != null && t < bocaFim);
                bool acabouFala = (boca != null && t >= bocaFim);
                if (acabouFala) boca = null;

                float atividade = Math.Max(0f, 1f - (t - ultimoMovimentoT) / 1.4f);

                // nada mudou e nada a dizer: não gastar CPU a redesenhar
                if (!forcarDesenho && !moveu && !falando && !acabouFala && atividade <= 0.001f && maiorDeslocamento < 0.08f)
                    return;
                if (forcarDesenho) dForca++;
                if (falando) dFala++;
                if (maiorDeslocamento >= 0.08f) dDesl++;
                if (atividade > 0.001f) dAtiv++;
                forcarDesenho = false;

                long c0 = Stopwatch.GetTimestamp();
                DesenharTudo(t, atividade);
                long c1 = Stopwatch.GetTimestamp();
                Apresentar();
                long c2 = Stopwatch.GetTimestamp();
                msDesenho += (c1 - c0) * 1000.0 / Stopwatch.Frequency;
                msApresentar += (c2 - c1) * 1000.0 / Stopwatch.Frequency;
                diagDesenhos++;            }
            catch (Exception)
            {
                // nunca deixar a animação derrubar a app
            }
        }

        void DesenharTudo(float t, float atividade)
        {
            gfx.Clear(Color.Transparent);
            float s = 96f * escala;

            List<Personagem> ordem = new List<Personagem>(ativos);
            ordem.Sort(delegate(Personagem a, Personagem b) { return a.Y.CompareTo(b.Y); });

            foreach (Personagem p in ordem)
            {
                if (p.Sprite == null || p.SpriteEscala != escala)
                {
                    if (p.Sprite != null) p.Sprite.Dispose();
                    p.Sprite = Desenho.GerarSprite(p, s);
                    p.SpriteEscala = escala;
                }
                float bob = (float)Math.Sin(t * 2.6 + p.Fase) * 2.6f * escala * atividade;
                gfx.DrawImageUnscaled(p.Sprite, (int)(p.X - p.Sprite.Width * 0.40f), (int)(p.Y - p.Sprite.Height * 0.66f + bob));
            }

            if (boca != null && t < bocaFim)
            {
                Desenho.Balao(gfx, boca.Nome, Escurecer(boca.Corpo), bocaTexto, boca.X, boca.Y, s, fNome, fTexto, escala, ClientRectangle);
            }
        }

        Color Escurecer(Color c)
        {
            int r = Math.Max(0, c.R - 90);
            int g = Math.Max(0, c.G - 90);
            int b = Math.Max(0, c.B - 90);
            if (r + g + b > 330) { r = Math.Max(0, r - 70); g = Math.Max(0, g - 70); b = Math.Max(0, b - 70); }
            return Color.FromArgb(r, g, b);
        }

        void Falar(Personagem p, string texto)
        {
            boca = p;
            bocaTexto = texto;
            bocaFim = (float)relogio.Elapsed.TotalSeconds + 6.5f;
        }

        void FalarAleatorio()
        {
            if (ativos.Count == 0) return;
            Random r = new Random();
            Personagem p = ativos[r.Next(ativos.Count)];
            if (r.NextDouble() < 0.3)
            {
                Falar(p, Dicas[r.Next(Dicas.Length)]);
            }
            else
            {
                Falar(p, p.Falas[r.Next(p.Falas.Length)]);
            }
        }

        // ---------------- interação ----------------
        void InstalarGancho()
        {
            try
            {
                procedimentoHook = GanchoRato;
                gancho = Win32.SetWindowsHookEx(Win32.WH_MOUSE_LL, procedimentoHook, Win32.GetModuleHandle(null), 0);
            }
            catch (Exception) { gancho = IntPtr.Zero; }
        }

        static IntPtr GanchoRato(int nCode, IntPtr wParam, IntPtr lParam)
        {
            try
            {
                if (nCode >= 0 && wParam == (IntPtr)Win32.WM_LBUTTONDOWN && instancia != null)
                {
                    Win32.MSLLHOOKSTRUCT m = (Win32.MSLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(Win32.MSLLHOOKSTRUCT));
                    instancia.AoClicar(new Point(m.pt.x, m.pt.y));
                }
            }
            catch (Exception) { }
            return Win32.CallNextHookEx(instancia != null ? instancia.gancho : IntPtr.Zero, nCode, wParam, lParam);
        }

        void AoClicar(Point ecra)
        {
            float lx = ecra.X - Bounds.Left;
            float ly = ecra.Y - Bounds.Top;
            float s = 96f * escala;

            Personagem alvo = null;
            foreach (Personagem p in ativos)
            {
                if (lx > p.X - s * 0.42f && lx < p.X + s * 0.42f && ly > p.Y - s * 0.55f && ly < p.Y + s * 0.50f)
                {
                    alvo = p;
                    break;
                }
            }
            if (alvo == null) return;

            int agora = Environment.TickCount;
            bool duplo = (agora - ultimoClique) < 420 && Math.Abs(ecra.X - ultimoPonto.X) < 8 && Math.Abs(ecra.Y - ultimoPonto.Y) < 8;
            ultimoClique = agora;
            ultimoPonto = ecra;

            if (duplo)
            {
                ultimoClique = -10000;
                AbrirUrl(Cfg.Canal);
                return;
            }

            Random r = new Random();
            Falar(alvo, alvo.Falas[r.Next(alvo.Falas.Length)]);
        }

        void AbrirUrl(string url)
        {
            try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); }
            catch (Exception) { }
        }

        // ---------------- bandeja ----------------
        void CriarIcone()
        {
            icone = new NotifyIcon();
            icone.Icon = ConstruirIcone();
            icone.Text = Cfg.Titulo;
            icone.Visible = true;

            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add(new ToolStripMenuItem("Falar agora", null, delegate { FalarAleatorio(); }));

            menuTodos = new ToolStripMenuItem("Todos os personagens", null, delegate { MostrarTodos(); });
            menuTodos.Checked = true;
            menu.Items.Add(menuTodos);
            foreach (Personagem p in bichos)
            {
                Personagem alvo = p;
                ToolStripMenuItem item = new ToolStripMenuItem(alvo.Nome, null, delegate { SoEste(alvo); });
                menusPersonagens.Add(item);
                menu.Items.Add(item);
            }

            menu.Items.Add(new ToolStripSeparator());

            ToolStripMenuItem tamanho = new ToolStripMenuItem("Tamanho");
            tamanho.DropDownItems.Add(new ToolStripMenuItem("Pequeno", null, delegate { MudarEscala(0.7f); }));
            tamanho.DropDownItems.Add(new ToolStripMenuItem("Médio", null, delegate { MudarEscala(1.0f); }));
            tamanho.DropDownItems.Add(new ToolStripMenuItem("Grande", null, delegate { MudarEscala(1.4f); }));
            menu.Items.Add(tamanho);

            ToolStripMenuItem mostrar = new ToolStripMenuItem("Mostrar/Ocultar", null, delegate { AlternarVisibilidade(); });
            menu.Items.Add(mostrar);

            menuIniciar = new ToolStripMenuItem("Iniciar com o Windows", null, delegate { AlternarArranque(); });
            menuIniciar.Checked = LerArranque();
            menu.Items.Add(menuIniciar);

            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(new ToolStripMenuItem("Abrir elenco (site)", null, delegate { AbrirUrl(Cfg.Site); }));
            menu.Items.Add(new ToolStripMenuItem("Canal do YouTube", null, delegate { AbrirUrl(Cfg.Canal); }));
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(new ToolStripMenuItem("Sair", null, delegate { Close(); }));

            icone.ContextMenuStrip = menu;
            icone.DoubleClick += delegate { AbrirUrl(Cfg.Site); };
        }

        Icon ConstruirIcone()
        {
            using (Bitmap b = new Bitmap(32, 32, PixelFormat.Format32bppArgb))
            {
                using (Graphics g = Graphics.FromImage(b))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.Clear(Color.Transparent);
                    using (SolidBrush fundo = new SolidBrush(Desenho.Cor(15, 23, 42)))
                        g.FillEllipse(fundo, 1, 1, 30, 30);
                    PointF[] hex = new PointF[6];
                    for (int i = 0; i < 6; i++)
                    {
                        double a = Math.PI / 180.0 * (60 * i - 90);
                        hex[i] = new PointF(16 + (float)Math.Cos(a) * 10f, 16 + (float)Math.Sin(a) * 10f);
                    }
                    g.FillPolygon(Brushes.White, hex);
                    using (SolidBrush olho = new SolidBrush(Desenho.Cor(30, 41, 59)))
                    {
                        g.FillEllipse(olho, 10, 15, 4, 4);
                        g.FillEllipse(olho, 18, 15, 4, 4);
                    }
                }
                IntPtr h = b.GetHicon();
                try { return (Icon)Icon.FromHandle(h).Clone(); }
                finally { Win32.DestroyIcon(h); }
            }
        }

        void MostrarTodos()
        {
            foreach (ToolStripMenuItem m in menusPersonagens) m.Checked = false;
            menuTodos.Checked = true;
            ativos = bichos;
            forcarDesenho = true;
        }

        void SoEste(Personagem alvo)
        {
            menuTodos.Checked = false;
            foreach (ToolStripMenuItem m in menusPersonagens) m.Checked = (m.Text == alvo.Nome);
            ativos = new List<Personagem>();
            ativos.Add(alvo);
            forcarDesenho = true;
        }

        void MudarEscala(float nova)
        {
            escala = nova;
            CriarFontes();
            Rectangle v = SystemInformation.VirtualScreen;
            ancho = Math.Min(v.Width, (int)(700f * escala));
            alto = Math.Min(v.Height, (int)(520f * escala));
            Bounds = new Rectangle(Bounds.Left, Bounds.Top, ancho, alto);
            PrepararSuperficie();
            forcarDesenho = true;
        }

        void AlternarVisibilidade()
        {
            if (Visible) { Hide(); }
            else { Show(); PrepararSuperficie(); Apresentar(); }
        }

        // ---------------- arranque com o Windows ----------------
        static bool LerArranque()
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", false))
                {
                    if (k == null) return false;
                    return k.GetValue(Cfg.RunKey) != null;
                }
            }
            catch (Exception) { return false; }
        }

        void AlternarArranque()
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
                {
                    if (k == null) return;
                    if (k.GetValue(Cfg.RunKey) == null)
                        k.SetValue(Cfg.RunKey, "\"" + Application.ExecutablePath + "\"");
                    else
                        k.DeleteValue(Cfg.RunKey, false);
                }
            }
            catch (Exception) { }
            menuIniciar.Checked = LerArranque();
        }

        // ---------------- modo de diagnóstico (--captura ficheiro.png) ----------------
        public void Capturar(string caminho)
        {
            PrepararSuperficie();
            float s = 96f * escala;
            int porLinha = 5;
            for (int i = 0; i < bichos.Count; i++)
            {
                int col = i % porLinha;
                int lin = i / porLinha;
                bichos[i].X = ancho * (col + 0.5f) / porLinha;
                bichos[i].Y = alto * (lin == 0 ? 0.52f : 0.88f);
            }
            Falar(bichos[bichos.Count - 1], "Tlim! Ouviu-se um prato a partir.");
            DesenharTudo((float)relogio.Elapsed.TotalSeconds, 0f);

            using (Bitmap vista = new Bitmap(ancho, alto))
            {
                using (Graphics g = Graphics.FromImage(vista))
                {
                    g.Clear(Color.FromArgb(223, 230, 238));
                    g.DrawImage(lienzo, 0, 0, ancho, alto);
                }
                vista.Save(caminho, ImageFormat.Png);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)        {
            try
            {
                if (gancho != IntPtr.Zero) Win32.UnhookWindowsHookEx(gancho);
                if (icone != null) { icone.Visible = false; icone.Dispose(); }
                if (dibBmp != IntPtr.Zero) Win32.DeleteObject(dibBmp);
                if (dibDc != IntPtr.Zero) Win32.DeleteDC(dibDc);
                if (gfx != null) gfx.Dispose();
                if (lienzo != null) lienzo.Dispose();
            }
            catch (Exception) { }
            base.OnFormClosing(e);
        }
    }

    static class Programa
    {
        [STAThread]
        static void Main(string[] args)
        {
            bool criado;
            using (Mutex trava = new Mutex(true, Cfg.MutexNome, out criado))
            {
                if (!criado) return;
                try { Win32.SetProcessDPIAware(); }
                catch (Exception) { }
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                if (args.Length >= 2 && args[0] == "--captura")
                {
                    Companheiro c = new Companheiro();
                    c.Capturar(args[1]);
                    return;
                }

                if (args.Length >= 3 && args[0] == "--diag")
                {
                    Companheiro c = new Companheiro();
                    c.DiagFicheiro = args[1];
                    c.DiagFim = float.Parse(args[2], System.Globalization.CultureInfo.InvariantCulture);
                    Application.Run(c);
                    return;
                }

                Application.Run(new Companheiro());
            }
        }
    }
}
