using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Sprint1
{
    /// <summary>
    /// Interação lógica para MainWindow.xam
    /// </summary>
    public partial class MainWindow : Window
    {
        // Criação de uma coleção de pessoas para ser armazenada e mostrada
        ObservableCollection<Pessoa> pessoas = new ObservableCollection<Pessoa>();

        /// <summary>
        /// Inicio da tela principal do projeto
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Botao para adicionar um novo registro
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void AdicionarBtn_Click(object sender, RoutedEventArgs e)
        {
            // Validação dos textos e numeros dentro dos inputs
            string nome = nomeTxt.Text.Trim();
            if (string.IsNullOrWhiteSpace(nome))
            {
                MessageBox.Show("O nome não pode estar vazio.");
                return;
            }

            if (!int.TryParse(minExTxt.Text, out int minutos))
            {
                MessageBox.Show("O campo 'Minutos de exercício' deve ser um número inteiro válido.");
                return;
            }
            if (minutos < 0)
            {
                MessageBox.Show("O valor de minutos não pode ser negativo.");
                return;
            }

            if (!double.TryParse(litrosTxt.Text, out double litros))
            {
                MessageBox.Show("O campo 'Litros de água' deve ser um número válido.");
                return;
            }
            if (litros < 0)
            {
                MessageBox.Show("O valor de litros não pode ser negativo.");
                return;
            }

            if (!int.TryParse(sonoTxt.Text, out int sono))
            {
                MessageBox.Show("O campo 'Horas de sono' deve ser um número inteiro válido.");
                return;
            }
            if (sono < 0)
            {
                MessageBox.Show("O valor de sono não pode ser negativo.");
                return;
            }

            // Se tudo estiver inserido corretamente o programa ira adicionar um novo registro na coleção
            Pessoa pessoa = new Pessoa(nome, minutos, litros, sono);
            pessoas.Add(pessoa);

            MessageBox.Show("Pessoa adicionada com sucesso!");
        }

        /// <summary>
        /// Botao para mostrar as estatísticas de todos os registros
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void EstatisticasBtn_Click(object sender, RoutedEventArgs e)
        {
            // Definição da soma de cada informação
            int somaMin = 0;
            double somaLitros = 0;
            int somaSono = 0;

            // Percorrer para cada pessoa e adicionar o dado a variavel
            foreach (Pessoa pessoa in pessoas)
            {
                somaMin += pessoa.Minutagem;
                somaLitros += pessoa.Litros;
                somaSono += pessoa.Sono;
            }

            // Saber o total de pessoas para tirar a média
            int total = pessoas.Count();

            // Tirar as médias
            double mediaMin = (double)somaMin / total;
            double mediaLitros = somaLitros / total;
            double mediaSono = (double)somaSono / total;

            // Mostrar em labels as médias
            mediaminTxt.Content = "Média de minutos: " + mediaMin + " minutos";
            medialitrosTxt.Content = "Média de água (L): " + mediaLitros + " litros";
            mediasonoTxt.Content = "Média de sono (H): " + mediaSono + " horas";
        }

        /// <summary>
        /// Botao para sair e fechar a aplicacao
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SairBtn_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        /// <summary>
        /// Botao para listar todos os cadastros
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ListarBtn_Click(object sender, RoutedEventArgs e)
        {
            pessoasDataGrid.ItemsSource = pessoas;
        }
    }
}
