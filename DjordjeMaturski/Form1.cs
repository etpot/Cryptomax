using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.IO;

namespace DjordjeMaturski
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        ToolStrip SifraToolStripMenu = new ToolStrip();//Osnovni tool strip
        private void Form1_Load(object sender, EventArgs e)
        {
            this.Controls.Add(SifraToolStripMenu);
            SifraToolStripMenu.BackColor = Color.Transparent;
            SifraToolStripMenu.Width = 300;//Dodavanje itema na tool strip
            SifraToolStripMenu.Items.Add("Transpozicija kolona");//Index item-a 0
            SifraToolStripMenu.Items.Add("Vižnjerova šifra");//Index item-a 1
            SifraToolStripMenu.Items.Add("One Time Pad");
            SifraToolStripMenu.Items.Add("Hilova šifra");
            SifraToolStripMenu.Items.Add("Cezarova šifra");
            SifraToolStripMenu.Items[0].ForeColor = Color.White;
            SifraToolStripMenu.Items[1].ForeColor = Color.White;
            SifraToolStripMenu.Items[2].ForeColor = Color.White;
            SifraToolStripMenu.Items[3].ForeColor = Color.White;
            SifraToolStripMenu.Items[4].ForeColor = Color.White;
            SifraToolStripMenu.Items[0].Click += new EventHandler(transpozicijakolona);
            SifraToolStripMenu.Items[1].Click += new EventHandler(viznjerova);
            SifraToolStripMenu.Items[2].Click += new EventHandler(otp);
            SifraToolStripMenu.Items[3].Click += new EventHandler(hilova_sifra);
            SifraToolStripMenu.Items[4].Click += new EventHandler(cezarova_sifra);
            unos.Width = 250;
            unos.Height = 150;
            unos.Top = 150;
            unos.Left = 80;
            ispis.Width = 250;
            ispis.Height = 150;
            ispis.Top = unos.Top;
            ispis.Left = unos.Left + 350;
            ispis.ReadOnly = true;
            kljuc.Width = 250;
            kljuc.Height = 50;
            kljuc.Top = unos.Top - 85;
            kljuc.Left = unos.Left;
            unos_natpis.ForeColor = Color.White;
            unos_natpis.Left = unos.Left;
            unos_natpis.Width =unos.Width;
            unos_natpis.Height = 20;
            unos_natpis.BackColor = Color.Transparent;
            unos_natpis.Text = "Polje za unos:";
            unos_natpis.Top = unos.Top -15;
            kljuc_natpis.Width = kljuc.Width;
            kljuc_natpis.Height = 20;
            kljuc_natpis.Text = "Unesite kljuc:";
            kljuc_natpis.ForeColor = Color.White;
            kljuc_natpis.Top = kljuc.Top - 15;
            kljuc_natpis.BackColor = Color.Transparent;
            kljuc_natpis.Left = kljuc.Left;
            sifrovanje.Width = 100;
            sifrovanje.Height = 50;
            sifrovanje.Top = 300;
            sifrovanje.Left = unos.Left;
            sifrovanje.Text = "ŠIFROVANJE";
            sifrovanje.BackColor = Color.Gray;
            desifrovanje.Width = 100;
            desifrovanje.Height = 50;
            desifrovanje.Top = 300;
            desifrovanje.Left = unos.Left + unos.Width / 2;
            desifrovanje.Text = "DEŠIFROVANJE";
            desifrovanje.BackColor = Color.Gray;
            kljuc.TabIndex = 0;
            unos.TabIndex = 1;
            sifrovanje.TabIndex = 2;
            desifrovanje.TabIndex = 3;
        }
        Label unos_natpis=new Label();
        Label ispis_natpis = new Label();
        Label kljuc_natpis = new Label();
        RichTextBox unos = new RichTextBox();
        RichTextBox ispis = new RichTextBox();
        RichTextBox kljuc = new RichTextBox();
        Button sifrovanje = new Button();
        Button desifrovanje = new Button();
        String ot = "";
        String key = "";
        //////////////////////////////////RESET///////////////////////////////////////////////////////
        private void reset()
        {
            this.Controls.Clear();
            unos.Text = "";
            ispis.Text = "";
            kljuc.Text = "";
            ot = "";
            key = "";
            this.Controls.Add(SifraToolStripMenu);
            sifrovanje.Click -= new EventHandler(viznjerovo_sifrovanje);
            desifrovanje.Click -= new EventHandler(viznjerovo_desifrovanje);
            sifrovanje.Click -= new EventHandler(transpozicijakolona_sifrovanje);
            desifrovanje.Click -= new EventHandler(transpozicijakolona_desifrovanje);
            sifrovanje.Click -= new EventHandler(otp_sifrovanje);
            desifrovanje.Click -= new EventHandler(otp_desifrovanje);
            sifrovanje.Click -= new EventHandler(hilova_sifra_sifrovanje); 
            sifrovanje.Click -= new EventHandler(cezarovo_sifrovanje);
            desifrovanje.Click -= new EventHandler(cezarovo_desifrovanje);
            this.Controls.Add(unos);
            this.Controls.Add(ispis);
            this.Controls.Add(unos_natpis);
        }
        //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        //////////////////////////////PREPRAVLJANJE TEKSTA///////////////////////////////////////////////////////////////////////
        private string prepravi(string a)
        {
            a = a.Replace(" ", "");
            a = a.Replace("!", "");
            a = a.Replace("?", "");
            a = a.Replace(".", "");
            a = a.Replace(",", "");
            a = a.Replace(":", "");
            a = a.Replace(";", "");
            a = a.Replace("'", "");
            a = a.Replace('"', Convert.ToChar(32));
            a = a.ToUpper();
            return a;
        }
        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        /// //////////////////////////////TRANSPOZICIJA KOLONA////////////////////////////////////////////////////////////////////////
        private void transpozicijakolona(object sender, EventArgs e)
        {
            reset();
            this.Controls.Add(sifrovanje);
            this.Controls.Add(desifrovanje);
            this.Controls.Add(kljuc);
            this.Controls.Add(kljuc_natpis);
            unos.Text = "";
            ispis.Text = "";
            kljuc.Text = "";
            desifrovanje.Click += new EventHandler(transpozicijakolona_desifrovanje);
            sifrovanje.Click += new EventHandler(transpozicijakolona_sifrovanje);
        }
        private static int[] GetShiftIndexes(string key)
        {
            int keyLength = key.Length;
            int[] indexes = new int[keyLength];
            List<KeyValuePair<int, char>> sortedKey = new List<KeyValuePair<int, char>>();
            int i;

            for (i = 0; i < keyLength; ++i)
                sortedKey.Add(new KeyValuePair<int, char>(i, key[i]));

            sortedKey.Sort(
                delegate (KeyValuePair<int, char> pair1, KeyValuePair<int, char> pair2) {
                    return pair1.Value.CompareTo(pair2.Value);
                }
            );

            for (i = 0; i < keyLength; ++i)
                indexes[sortedKey[i].Key] = i;

            return indexes;
        }
        public static string Encipher(string input, string key, char padChar)
        {
            input = (input.Length % key.Length == 0) ? input : 
            input.PadRight(input.Length - (input.Length % key.Length) + key.Length, padChar);
            StringBuilder output = new StringBuilder();
            int totalChars = input.Length;
            int totalColumns = key.Length;
            int totalRows = (int)Math.Ceiling((double)totalChars / totalColumns);
            char[,] rowChars = new char[totalRows, totalColumns];
            char[,] colChars = new char[totalColumns, totalRows];
            char[,] sortedColChars = new char[totalColumns, totalRows];
            int currentRow, currentColumn, i, j;
            int[] shiftIndexes = GetShiftIndexes(key);

            for (i = 0; i < totalChars; ++i)
            {
                currentRow = i / totalColumns;
                currentColumn = i % totalColumns;
                rowChars[currentRow, currentColumn] = input[i];
            }

            for (i = 0; i < totalRows; ++i)
                for (j = 0; j < totalColumns; ++j)
                    colChars[j, i] = rowChars[i, j];

            for (i = 0; i < totalColumns; ++i)
                for (j = 0; j < totalRows; ++j)
                    sortedColChars[shiftIndexes[i], j] = colChars[i, j];

            for (i = 0; i < totalChars; ++i)
            {
                currentRow = i / totalRows;
                currentColumn = i % totalRows;
                output.Append(sortedColChars[currentRow, currentColumn]);
            }

            return output.ToString();
        }
        private void transpozicijakolona_sifrovanje(object sender, EventArgs e)
        {
            ispis.Text = Encipher(unos.Text, kljuc.Text, '-');
        }
        //////////////////////////////////////////////////////////////////////////
        public static string Decipher(string input, string key)
        {
            StringBuilder output = new StringBuilder();
            int totalChars = input.Length;
            int totalColumns = (int)Math.Ceiling((double)totalChars / key.Length);
            int totalRows = key.Length;
            char[,] rowChars = new char[totalRows, totalColumns];
            char[,] colChars = new char[totalColumns, totalRows];
            char[,] unsortedColChars = new char[totalColumns, totalRows];
            int currentRow, currentColumn, i, j;
            int[] shiftIndexes = GetShiftIndexes(key);

            for (i = 0; i < totalChars; ++i)
            {
                currentRow = i / totalColumns;
                currentColumn = i % totalColumns;
                rowChars[currentRow, currentColumn] = input[i];
            }

            for (i = 0; i < totalRows; ++i)
                for (j = 0; j < totalColumns; ++j)
                    colChars[j, i] = rowChars[i, j];

            for (i = 0; i < totalColumns; ++i)
                for (j = 0; j < totalRows; ++j)
                    unsortedColChars[i, j] = colChars[i, shiftIndexes[j]];

            for (i = 0; i < totalChars; ++i)
            {
                currentRow = i / totalRows;
                currentColumn = i % totalRows;
                output.Append(unsortedColChars[currentRow, currentColumn]);
            }

            return output.ToString();
        }
        private void transpozicijakolona_desifrovanje(object sender, EventArgs e)
        {
            ispis.Text = Decipher(unos.Text, kljuc.Text);
        }
   
        /// ///////////////////////////////////VIZNEJR///////////////////////////////////////////////////////////////////
        private void viznjerova(object sender, EventArgs e)
        {
            reset();
            this.Controls.Add(sifrovanje);
            this.Controls.Add(desifrovanje);
            this.Controls.Add(kljuc);
            this.Controls.Add(kljuc_natpis);
            unos.Text = "";
            ispis.Text = "";
            sifrovanje.Click += new EventHandler(viznjerovo_sifrovanje);
            desifrovanje.Click += new EventHandler(viznjerovo_desifrovanje);

        }
        private void viznjerovo_sifrovanje(object sender, EventArgs e)
        {
            ot= unos.Text;
            ot = prepravi(ot);
            int zamjena;//Varijavbla za smjestanje rednog broja slova zatvorenog teksta
            string kljuc_s = kljuc.Text;
            kljuc_s = kljuc_s.ToUpper();
            kljuc_s = kljuc_s.Replace(" ", "");
            char[] slova = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();
            string zatvoren = "";//Varijabla za zatvoreni tekst
            int br = ot.Length;
            while (kljuc_s.Length < br)
            {
                kljuc_s += kljuc_s;
            }
            for (int i = 0; i < br; i++)
            {
                zamjena = ((Convert.ToInt16(ot[i]) - 65) + (Convert.ToInt16(kljuc_s[i]) - 65)) % 26;
                zatvoren += Convert.ToString(slova[zamjena]);
            }
            ispis.Text = zatvoren;
        }
        private void viznjerovo_desifrovanje(object sender, EventArgs e)
        {
            ot = "";
            ot= unos.Text;
            ot = prepravi(ot);
            key = "";
            key= kljuc.Text;
            prepravi(key);
            char[] slova = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();
            string otvoren_tekst = "";
            int zamjena;
            while (key.Length <key.Length)
                key+= key;
            for (int i = 0; i < ot.Length; i++)
            {
                zamjena = ((Convert.ToInt16(ot[i])) - 65) - ((Convert.ToInt16(key[i])) - 65);
                if (zamjena < 0)
                    zamjena += 26;
                otvoren_tekst += Convert.ToString(slova[zamjena]);
            }
            this.Controls.Add(ispis);
            ispis.Text = otvoren_tekst;
        }
        /////////////////////////////////SEKVENCIJALNA//////////////////////////////////////////////////////////////////
        /// //////////////////////////////////ONE TIME PAD////////////////////////////////////////////////////////////////////
        private void otp(object sender, EventArgs e)
        {
            reset();
            this.Controls.Add(sifrovanje);
            this.Controls.Add(desifrovanje);
            sifrovanje.Click += new EventHandler(otp_sifrovanje);
            desifrovanje.Click += new EventHandler(otp_desifrovanje);
        }
        private void otp_sifrovanje(object sender, EventArgs e)
        {
            ot= unos.Text;
            ot = prepravi(ot);
            byte[] secret = Encoding.ASCII.GetBytes(ot);

            byte[] encoded = new byte[secret.Length];

            byte[] key = new byte[secret.Length];
            var rnd = new Random();
            rnd.NextBytes(key);


            for (int i = 0; i < secret.Length; i++)
            {
                encoded[i] = (byte)(secret[i] ^ key[i]);
            }
            ispis.Text = Encoding.ASCII.GetString(encoded);
        }
        private void otp_desifrovanje(object sender, EventArgs e)
        {
            ot = "";
            ot= unos.Text;
            ot = prepravi(ot);
            byte[] secret = Encoding.ASCII.GetBytes(ot);

            byte[] encoded = new byte[secret.Length];
            byte[] decoded = new byte[secret.Length];

            byte[] key = new byte[secret.Length];
            var rnd = new Random();
            rnd.NextBytes(key);


            for (int i = 0; i < secret.Length; i++)
            {
                encoded[i] = (byte)(secret[i] ^ key[i]);
            }

            for (int i = 0; i < encoded.Length; i++)
            {
                decoded[i] = (byte)(encoded[i] ^ key[i]);
            }
            ispis.Text = Encoding.ASCII.GetString(decoded);
        }
        /// //////////////////////////////////////////////////////////////////////////////////////////////////////
        /// //////////////////////////HILOVA SIFRA///////////////////////////////////////////////////////////////
        private void hilova_sifra(object sender, EventArgs e)
        {
            reset();
            this.Controls.Add(sifrovanje);
            sifrovanje.Click += new EventHandler(hilova_sifra_sifrovanje);
        }
        private void hilova_sifra_sifrovanje(object sender, EventArgs e)
        {
            int i, j, sum = 0, end = 0;
            int[,] mtrx = new int[25, 25];
            int[,] ans = new int[25, 1];
            string text = "";
            text =unos.Text;
            char[] txt = text.ToCharArray();
            end = txt.Length;

            for (i = 0; i < end; i++)
            {
                txt[i] = Convert.ToChar(txt[i] - 'A');
            }
            Random rnd = new Random();
            for (i = 0; i < end; i++)
            {
                for (j = 0; j < end; j++)
                {
                    mtrx[i, j] = rnd.Next();
                }
            }
            for (i = 0; i < end; i++)
            {
                sum = 0;
                for (j = 0; j < end; j++)
                {
                    sum += mtrx[i, j] * (int)txt[j];
                }
                ans[i, 0] = sum;
            }
            string output= "";
            for (i = 0; i < end; i++)
            {
                char cipher = (char)(((ans[i, 0]) % 26) + 97);
                output+= cipher;
            }
            ispis.Text = output;
        }
        /////////////////////////////////////////////////////////////////////////////
        private void cezarova_sifra(object sender, EventArgs e) {
            reset();
            this.Controls.Add(sifrovanje);
            this.Controls.Add(desifrovanje);
            this.Controls.Add(kljuc);
            this.Controls.Add(kljuc_natpis);
            Label c = new Label();
            this.Controls.Add(c);
            c.Top = kljuc_natpis.Top - 20;
            c.Width = kljuc.Width;
            c.Left = kljuc.Left;
            c.Text = "Unos mora biti broj";
            c.ForeColor = Color.White;
            c.BackColor = Color.Tomato;
            sifrovanje.Click += new EventHandler(cezarovo_sifrovanje);
            desifrovanje.Click += new EventHandler(cezarovo_desifrovanje);
        }
        private void cezarovo_sifrovanje(object sender, EventArgs e)
        {
            int k = Convert.ToInt16(kljuc.Text);
            ot = unos.Text;
            ot=prepravi(ot);
            int l = ot.Length;
            int[] niz = new int[l];
            char[] slova = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();
            string s = "";
            for (int i = 0; i < l; i++)
            {
                niz[i] = Convert.ToInt16(ot[i]) + k-65;
                if (niz[i] > 24)
                {
                    niz[i] -= 25;
                }
                s += Convert.ToString(slova[niz[i]]);

            }
            ispis.Text =s;

        }
        private void cezarovo_desifrovanje(object sender, EventArgs e)
        {
            ot = "";
            int k = Convert.ToInt16(kljuc.Text);
            ot = unos.Text;
            ot = prepravi(ot);
            int l = ot.Length;
            int[] niz = new int[l];
            char[] slova = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();
            string s = "";
            for (int i = 0; i < l; i++)
            {
                niz[i] = Convert.ToInt16(ot[i]) - k - 65;
                if (niz[i] <0)
                {
                    niz[i] += 26;
                }
                s += Convert.ToString(slova[niz[i]]);

            }
            ispis.Text = s;

        }
    } 
}

