using System.Data;
using WinFormsAppCRUD.Repositories;

namespace WinFormsAppCRUD
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ReadClients();
        }

        private void ReadClients()
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("ID");
            dataTable.Columns.Add("Name");
            dataTable.Columns.Add("Email");
            dataTable.Columns.Add("Phone");
            dataTable.Columns.Add("Date");


            var respo = new ClientRepository();
            var clients = respo.GetClients();

            //every client in the clients list, we add row to the table
            foreach (var client in clients)
            {
                var row = dataTable.NewRow();
                row["ID"] = client.id;
                row["Name"] = client.firstName + " " + client.lastName;
                row["Email"] = client.email;
                row["Phone"] = client.phone;
                row["Date"] = client.createdAT;

                dataTable.Rows.Add(row);
            }

            this.clientsTable.DataSource = dataTable;
        }

        private void btnAddClient_Click(object sender, EventArgs e)
        {
            CreatedEditForm form = new CreatedEditForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                //update the list of clients
                ReadClients();
            }
        }

        private void btnEditClient_Click(object sender, EventArgs e)
        {
            var val = this.clientsTable.SelectedRows[0].Cells[0].Value.ToString();

            //if this statement is true, that's mean we dont have valid client ID
            if (val == null || val.Length == 0)
            {
                return;
            }

            int clientId = int.Parse(val);

            var repo = new ClientRepository();
            var client = repo.GetClient(clientId);

            if (client == null)
            {
                return;
            }

            CreatedEditForm form = new CreatedEditForm();
            form.EditClient(client);
            if (form.ShowDialog() == DialogResult.OK)
            {
                ReadClients();
            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var val = this.clientsTable.SelectedRows[0].Cells[0].Value.ToString();

            if (val == null || val.Length == 0)
            {
                return;
            }

            int clientId = int.Parse(val);

            DialogResult dialogResult = MessageBox.Show("Are you sure you want to delete this client?",
                 "Delete Client", MessageBoxButtons.YesNo);

            if(dialogResult == DialogResult.No)
            {
                return;

            }

            //to delete client, we need client repository
            var repo = new ClientRepository();  
            repo.DeleteClient(clientId);

            //update or refresh the list of clients
            ReadClients();

        }
    }
}
