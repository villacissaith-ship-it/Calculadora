using System;
using System.Drawing;
using System.Windows.Forms;

namespace CalculadoraCS
{
    public partial class Form1 : Form
    {
        private double acumulado = 0;
        private string operador = "";
        private bool nuevaEntrada = true;

        public Form1()
        {
            Text = "Calculadora C#";
            Size = new Size(320, 480);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.FromArgb(30, 30, 30);
            Font = new Font("Segoe UI", 10);
            InicializarComponentes2();
        }

        private void InicializarComponentes2()
        {
            Panel panelPrincipal = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(30, 30, 30) };
            Controls.Add(panelPrincipal);

            // PANEL PANTALLA
            Panel panelPantalla = new Panel { Width = 278, Height = 80, Top = 12, Left = 12, BackColor = Color.FromArgb(20, 20, 20), BorderStyle = BorderStyle.FixedSingle };
            panelPrincipal.Controls.Add(panelPantalla);

            TextBox txtPantalla = new TextBox { Name = "txtPantalla", Dock = DockStyle.Fill, Text = "0", TextAlign = HorizontalAlignment.Right, Font = new Font("Segoe UI", 24, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.FromArgb(20, 20, 20), BorderStyle = BorderStyle.None, ReadOnly = true };
            panelPantalla.Controls.Add(txtPantalla);

            // PANEL BOTONES SUPERIORES
            Panel panelSuperior = new Panel { Width = 278, Height = 60, Top = 104, Left = 12, BackColor = Color.FromArgb(30, 30, 30) };
            panelPrincipal.Controls.Add(panelSuperior);

            string[] etiqSup = { "C", "←", "%" };
            Color[] coloresSup = { Color.FromArgb(200, 80, 80), Color.FromArgb(70, 70, 70), Color.FromArgb(70, 70, 70) };
            for (int i = 0; i < etiqSup.Length; i++)
            {
                Button btn = CrearBoton(etiqSup[i], coloresSup[i]);
                btn.Left = i * 93; btn.Top = 0; btn.Width = 86;
                panelSuperior.Controls.Add(btn);
                btn.Click += ManejarClick;
            }

            // PANEL OPERADORES
            Panel panelOperadores = new Panel { Width = 278, Height = 60, Top = 174, Left = 12, BackColor = Color.FromArgb(30, 30, 30) };
            panelPrincipal.Controls.Add(panelOperadores);

            string[] etiqOp = { "/", "*", "-", "+" };
            for (int i = 0; i < etiqOp.Length; i++)
            {
                Button btn = CrearBoton(etiqOp[i], Color.FromArgb(180, 120, 40));
                btn.Left = i * 70; btn.Top = 0;
                panelOperadores.Controls.Add(btn);
                btn.Click += ManejarClick;
            }

            // PANEL NÚMEROS
            Panel panelNumeros = new Panel { Width = 278, Height = 190, Top = 244, Left = 12, BackColor = Color.FromArgb(30, 30, 30) };
            panelPrincipal.Controls.Add(panelNumeros);

            string[,] filas = { { "7", "8", "9" }, { "4", "5", "6" }, { "1", "2", "3" }, { ".", "0", "=" } };
            for (int fila = 0; fila < 4; fila++)
                for (int col = 0; col < 3; col++)
                {
                    string etiq = filas[fila, col];
                    Color color = etiq == "=" ? Color.FromArgb(50, 150, 80) : Color.FromArgb(55, 55, 55);
                    Button btn = CrearBoton(etiq, color);
                    btn.Left = col * 93; btn.Top = fila * 46;
                    panelNumeros.Controls.Add(btn);
                    btn.Click += ManejarClick;
                }
        }

        private Button CrearBoton(string texto, Color fondo)
        {
            return new Button { Text = texto, Width = 80, Height = 40, FlatStyle = FlatStyle.Flat, BackColor = fondo, ForeColor = Color.White, Font = new Font("Segoe UI", 14, FontStyle.Bold), FlatAppearance = { BorderSize = 0 }, Cursor = Cursors.Hand };
        }

        private void ManejarClick(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string valor = btn.Text;
            TextBox pantalla = (TextBox)Controls.Find("txtPantalla", true)[0];

            switch (valor)
            {
                case "C": pantalla.Text = "0"; acumulado = 0; operador = ""; nuevaEntrada = true; break;
                case "←": pantalla.Text = pantalla.Text.Length > 1 ? pantalla.Text.Remove(pantalla.Text.Length - 1) : "0"; break;
                case "%": if (double.TryParse(pantalla.Text, out double pct)) pantalla.Text = (pct / 100).ToString(); break;
                case "+":
                case "-":
                case "*":
                case "/":
                    if (double.TryParse(pantalla.Text, out double v1)) acumulado = v1;
                    operador = valor; nuevaEntrada = true; break;
                case "=":
                    if (!string.IsNullOrEmpty(operador) && double.TryParse(pantalla.Text, out double v2))
                    {
                        double r = operador switch { "+" => acumulado + v2, "-" => acumulado - v2, "*" => acumulado * v2, "/" => v2 != 0 ? acumulado / v2 : double.NaN, _ => v2 };
                        pantalla.Text = double.IsNaN(r) ? "Error: div/0" : r.ToString("G10");
                        operador = ""; nuevaEntrada = true;
                    }
                    break;
                case ".":
                    if (nuevaEntrada) { pantalla.Text = "0"; nuevaEntrada = false; }
                    if (!pantalla.Text.Contains(".")) pantalla.Text += ".";
                    break;
                default:
                    pantalla.Text = (nuevaEntrada || pantalla.Text == "0") ? valor : pantalla.Text + valor;
                    nuevaEntrada = false;
                    break;
            }
        }
    }
}