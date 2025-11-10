using System.Windows.Forms;

namespace Lab4_2212426_NHHNghia
{
    // Thin wrapper to represent the Bill History view for a table.
    // Inherits existing TableBillsForm to reuse UI/logic.
    public class BillHistoryForm : TableBillsForm
    {
        public BillHistoryForm(int tableId) : base(tableId)
        {
            this.Text = "L?ch s? hóa ??n";
        }
    }
}