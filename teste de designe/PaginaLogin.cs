
using System.Runtime.InteropServices;

namespace teste_de_designe
{
    //Arredondamento dos botões para dar mais charme na pagina inicial . e com o codigo deleteObject 
    //que impede que vaze memoria e deixe o programa mais lento
    public partial class PaginaLogin : Form
    {
        private void ArredondarBotao()
        {
            IntPtr hRgn;

            hRgn = CreateRoundRectRgn(0, 0, btnCadastrar.Width, btnCadastrar.Height, 20, 20);
            btnCadastrar.Region = Region.FromHrgn(hRgn);
            DeleteObject(hRgn);

            hRgn = CreateRoundRectRgn(0, 0, btnEntrar.Width, btnEntrar.Height, 20, 20);
            btnEntrar.Region = Region.FromHrgn(hRgn);
            DeleteObject(hRgn);

            hRgn = CreateRoundRectRgn(0, 0, btnEsqueciSenha.Width, btnEsqueciSenha.Height, 20, 20);
            btnEsqueciSenha.Region = Region.FromHrgn(hRgn);
            DeleteObject(hRgn);
        }

        //Arredondamento dos textbox para dar mais charme na pagina inicial , e com o codigo deleteObject 
        //que impede que vaze memoria e deixe o programa mais lento
        private void ArredondarTextBox()
        {
            IntPtr hRgn;

            hRgn = CreateRoundRectRgn(0, 0, txtE_mail.Width, txtE_mail.Height, 15, 15);
            txtE_mail.Region = Region.FromHrgn(hRgn);
            DeleteObject(hRgn);

            hRgn = CreateRoundRectRgn(0, 0, txtSenha.Width, txtSenha.Height, 15, 15);
            txtSenha.Region = Region.FromHrgn(hRgn);
            DeleteObject(hRgn);
        }
        public PaginaLogin()
        {
            //Códido da Classe panel inserida na pagina inicial.
            InitializeComponent();
            pictureBox1.Controls.Add(panelTransparente1);
            Controls.Add(pictureBox1);

            this.SetStyle(ControlStyles.OptimizedDoubleBuffer |
                          ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint, true);

            this.UpdateStyles();
            panelTransparente1.BackColor = Color.FromArgb(100, 160, 220, 190);

            


        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //Jogo de cores do panel para deixar em uma tonalidade mais exverdeado e transparente .
            panelTransparente1.Region = System.Drawing.Region.FromHrgn(
            CreateRoundRectRgn(0, 0, panelTransparente1.Width, panelTransparente1.Height, 30, 30));

            panelTransparente1.BackColor = Color.FromArgb(100, 160, 220, 190);
            panelTransparente1.Region = Region.FromHrgn(
    CreateRoundRectRgn(0, 0, panelTransparente1.Width, panelTransparente1.Height, 30, 30));

            ArredondarBotao();
            ArredondarTextBox();


        }
        

        //Declaraçâo de uma função externa que existe na biblioteca, tambem utilizado para arredondar os campos.
        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn
        (
            int nLeftRect,
            int nTopRect,
            int nRightRect,
            int nBottomRect,
            int nWidthEllipse,
            int nHeightEllipse
        );

        // DLL para liberar memória (ESSENCIAL)
        [DllImport("gdi32.dll")]
        private static extern bool DeleteObject(IntPtr hObject);


    }
}