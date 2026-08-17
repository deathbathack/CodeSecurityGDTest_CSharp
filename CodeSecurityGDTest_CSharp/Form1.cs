using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace CodeSecurityGDTest_CSharp
{
    public partial class Form1 : Form
    {
        // ❌ Hardcoded API Key
        private string apiKey = "12345-SECRET-API-KEY-ABCDE";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void btnTest_Click(object sender, EventArgs e)
        {
            // ❌ Variable nunca usada
            string unusedVariable = "No se usa";

            // ❌ Uso inseguro de Random
            Random rnd = new Random();
            int token = rnd.Next(1000, 9999);
            MessageBox.Show("Token generado: " + token);

            // ❌ Path Traversal
            string fileName = txtFile.Text;
            string fullPath = Path.Combine(@"C:\datos\", fileName);
            string content = File.ReadAllText(fullPath);

            // ❌ SQL Injection (concatenación directa)
            string userInput = txtFile.Text;
            string query = "SELECT * FROM Usuarios WHERE Nombre = '" + userInput + "'";

            // ❌ Cripto insegura (MD5)
            using (MD5 md5 = MD5.Create())
            {
                byte[] hash = md5.ComputeHash(Encoding.UTF8.GetBytes(userInput));
            }
        }
    }
}