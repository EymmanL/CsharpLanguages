using System.ComponentModel;

namespace UrbanSilogRemake
{
    public partial class SupplierPage : UserControl
    {
        private readonly BindingList<SupplierRecord> _suppliers;

        public SupplierPage(BindingList<SupplierRecord> suppliers)
        {
            _suppliers = suppliers;
            InitializeComponent();
            supplierGridView.DataSource = _suppliers;
            supplierCountLabel.Text = $"{_suppliers.Count} suppliers  •  Changes are temporary for this session";
        }

        private void addSupplierButton_Click(object? sender, EventArgs e)
        {
            var supplier = new SupplierRecord { Company = "New supplier" };
            _suppliers.Add(supplier);
            var rowIndex = supplierGridView.Rows.Count - 1;
            supplierGridView.CurrentCell = supplierGridView.Rows[rowIndex].Cells[0];
            supplierGridView.BeginEdit(true);
        }

        private void removeSupplierButton_Click(object? sender, EventArgs e)
        {
            if (supplierGridView.CurrentRow?.DataBoundItem is not SupplierRecord supplier)
                return;

            _suppliers.Remove(supplier);
            supplierCountLabel.Text = $"{_suppliers.Count} suppliers  •  Changes are temporary for this session";
        }

        private void supplierGridView_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            supplierCountLabel.Text = $"{_suppliers.Count} suppliers  •  Changes are temporary for this session";
        }
    }
}
