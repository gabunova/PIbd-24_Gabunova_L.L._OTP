using ProjectFuelAccounting.Reports;
using ProjectFuelAccounting.Repositories;
using Unity;

namespace ProjectFuelAccounting.Forms;

public partial class FormCarFuelReport : Form
{
    private readonly IUnityContainer _container;

    public FormCarFuelReport(IUnityContainer container, ICarRepository carRepository)
    {
        InitializeComponent();
        _container = container ?? throw new ArgumentNullException(nameof(container));
        if (carRepository == null)
        {
            throw new ArgumentNullException(nameof(carRepository));
        }

        comboBoxCar.DataSource = carRepository.ReadCars().ToList();
        comboBoxCar.ValueMember = "Id";
    }

    private void ButtonSelectFilePath_Click(object? sender, EventArgs e)
    {
        using var sfd = new SaveFileDialog
        {
            Filter = "Excel Files | *.xlsx"
        };

        if (sfd.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        textBoxFilePath.Text = sfd.FileName;
    }

    private void ButtonMakeReport_Click(object? sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(textBoxFilePath.Text))
            {
                throw new Exception("Отсутствует имя файла для отчета");
            }

            if (comboBoxCar.SelectedIndex < 0)
            {
                throw new Exception("Не выбран автомобиль");
            }

            if (dateTimePickerDateEnd.Value.Date < dateTimePickerDateBegin.Value.Date)
            {
                throw new Exception("Дата начала должна быть не позже даты окончания");
            }

            if (_container.Resolve<TableReport>().CreateTable(
                textBoxFilePath.Text,
                (int)comboBoxCar.SelectedValue!,
                dateTimePickerDateBegin.Value,
                dateTimePickerDateEnd.Value))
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