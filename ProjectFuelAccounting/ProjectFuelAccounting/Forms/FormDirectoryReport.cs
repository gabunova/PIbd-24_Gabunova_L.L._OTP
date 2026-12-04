using ProjectFuelAccounting.Reports;
using Unity;

namespace ProjectFuelAccounting.Forms;

public partial class FormDirectoryReport : Form
{
    private readonly IUnityContainer _container;

    public FormDirectoryReport(IUnityContainer container)
    {
        InitializeComponent();
        _container = container ?? throw new ArgumentNullException(nameof(container));
    }

    private void ButtonBuild_Click(object? sender, EventArgs e)
    {
        try
        {
            if (!checkBoxDrivers.Checked && !checkBoxCars.Checked && !checkBoxRoutes.Checked)
            {
                throw new Exception("Не выбран ни один справочник для выгрузки");
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "Docx Files | *.docx"
            };

            if (sfd.ShowDialog() != DialogResult.OK)
            {
                throw new Exception("Не выбран файл для отчета");
            }

            if (_container.Resolve<DocReport>().CreateDoc(
                sfd.FileName,
                checkBoxDrivers.Checked,
                checkBoxCars.Checked,
                checkBoxRoutes.Checked))
            {
                MessageBox.Show("Документ сформирован", "Формирование документа",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Возникли ошибки при формировании документа. Подробности в логах",
                    "Формирование документа", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка при создании отчета",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}