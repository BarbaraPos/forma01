using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;



namespace ConsoleApp1
{
    public class FormaZaPrijavu : Form
    {
        Button Prijava = new Button();
        TextBox KorisnickoIme = new TextBox();
        TextBox Lozinka = new TextBox();
        Label KorisnickoImeLabel = new Label();
        Label LozinkaLabel = new Label();

        public FormaZaPrijavu()
        {
            this.Text = "Prijava";
            this.Size = new Size(300, 200);
            KorisnickoImeLabel.Text = "Korisničko ime:";
            KorisnickoImeLabel.Location = new Point(10, 20);
            KorisnickoIme.Location = new Point(120, 20);
            KorisnickoIme.Width = 150;
            LozinkaLabel.Text = "Lozinka:";
            LozinkaLabel.Location = new Point(10, 60);
            Lozinka.Location = new Point(120, 60);
            Lozinka.Width = 150;
            Lozinka.PasswordChar = '*';
            Prijava.Text = "Prijavi se";
            Prijava.Location = new Point(100, 100);
            Prijava.Click += Prijava_Click;
            this.Controls.Add(KorisnickoImeLabel);
            this.Controls.Add(KorisnickoIme);
            this.Controls.Add(LozinkaLabel);
            this.Controls.Add(Lozinka);
            this.Controls.Add(Prijava);
        }
        private void Prijava_Click(object sender, EventArgs e)
        {
            if (KorisnickoIme.Text == "barbara.posavec" && Lozinka.Text == "E")
            {
                MessageBox.Show("Uspješna prijava!");
            }
            else
            {
                MessageBox.Show("Neispravno korisničko ime ili lozinka.Pokušajte ponovo.");
            }


        }

    }
}
