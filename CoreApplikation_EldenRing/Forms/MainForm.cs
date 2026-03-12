using System.Collections;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Data.Common;
using System.Collections.Generic;

namespace CoreApplikation_EldenRing
{
    public partial class MainForm : Form
    {
        public string DB_Connection = "Server=DESKTOP-8A86NET;Database=EldenRing;Integrated Security=true;TrustServerCertificate=true";
        private DataView currentView;

        public MainForm()
        {
            InitializeComponent();

            string itemsQuery = "SELECT * FROM Region";

            using (SqlConnection connection = new SqlConnection(DB_Connection))
            {
                try
                {
                    // SqlDataAdapter handles opening/closing the connection for you
                    SqlDataAdapter adapter = new SqlDataAdapter(itemsQuery, connection);
                    DataTable dataTable = new DataTable();

                    adapter.Fill(dataTable); // Fills the table with database results
                    dataGridView1.DataSource = dataTable; // Displays data in the UI grid
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selected = comboBox1.SelectedItem.ToString();

            using (SqlConnection connection = new SqlConnection(DB_Connection))
            {
                try
                {
                    SqlCommand cmd;
                    DataTable table = new DataTable();


                    if (selected == "Enemies")
                    {
                        string queryEnemies = "SELECT e.enemy_name, l.location_name, e.base_hp, e.base_runes, r.region_name " +
                            "FROM Enemy e " +
                            "JOIN MapLocation l ON e.location_id = l.location_id " +
                            "JOIN Region r ON l.region_id = r.region_id";

                        cmd = new SqlCommand(queryEnemies, connection);
                        cmd.CommandType = CommandType.Text;
                    }

                    else if (selected == "Bosses")
                    {
                        string queryBosses = "SELECT b.boss_name, l.location_name, r.region_name " +
                            "FROM Boss b " +
                            "JOIN MapLocation l ON b.location_id = l.location_id " +
                            "JOIN Region r ON l.region_id = r.region_id";
                        cmd = new SqlCommand(queryBosses, connection);
                        cmd.CommandType = CommandType.Text;
                    }

                    else if (selected == "Regions")
                    {
                        string queryRegions = "SELECT region_name, region_description " +
                            "FROM Region";
                        cmd = new SqlCommand(queryRegions, connection);
                        cmd.CommandType = CommandType.Text;
                    }
                    else if (selected == "Items")
                    {
                        string queryItems = "SELECT item_name, item_description, item_type, item_weight, sell_value FROM Items";

                        cmd = new SqlCommand(queryItems, connection);
                        cmd.CommandType = CommandType.Text;
                        
                    }
                    else if (selected == "Boss Drops")
                    {
                        string queryBoss_Drops = "SELECT b.boss_name, i.item_name, d.drop_type " +
                            "FROM Boss_Drops d " +
                            "JOIN Boss b ON b.boss_id = d.boss_id " +
                            "JOIN items i ON i.item_id = d.item_id";
                        cmd = new SqlCommand(queryBoss_Drops, connection);
                        cmd.CommandType = CommandType.Text;
                    }
                    else
                    {
                        return;
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    adapter.Fill(table);

                    currentView = new DataView(table);
                    dataGridView1.DataSource = currentView;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (currentView == null) return;

            string searchText = textBox1.Text.ToLower();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                currentView.RowFilter = "";
                return;
            }

            List<string> filters = new List<string>();

            foreach (DataColumn column in currentView.Table.Columns)
            {
                filters.Add($"CONVERT([{column.ColumnName}], 'System.String') LIKE '%{searchText}%'");
            }

            currentView.RowFilter = string.Join(" OR ", filters);
        }

        public static int LevenshteinDistance(string s, string t)
        {
            int[,] d = new int[s.Length + 1, t.Length + 1];

            for (int i = 0; i <= s.Length; i++)
                d[i, 0] = i;

            for (int j = 0; j <= t.Length; j++)
                d[0, j] = j;

            for (int i = 1; i <= s.Length; i++)
            {
                for (int j = 1; j <= t.Length; j++)
                {
                    int cost = (t[j - 1] == s[i - 1]) ? 0 : 1;

                    d[i, j] = Math.Min(
                        Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1),
                        d[i - 1, j - 1] + cost
                    );
                }
            }

            return d[s.Length, t.Length];
        }

    }
}
