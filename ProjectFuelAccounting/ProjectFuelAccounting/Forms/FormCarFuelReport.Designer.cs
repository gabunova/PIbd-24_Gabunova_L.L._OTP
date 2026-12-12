namespace ProjectFuelAccounting.Forms;

partial class FormCarFuelReport
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        labelFilePath = new Label();
        textBoxFilePath = new TextBox();
        buttonSelectFilePath = new Button();
        labelCar = new Label();
        comboBoxCar = new ComboBox();
        labelDateBegin = new Label();
        dateTimePickerDateBegin = new DateTimePicker();
        labelDateEnd = new Label();
        dateTimePickerDateEnd = new DateTimePicker();
        buttonMakeReport = new Button();
        SuspendLayout();

        labelFilePath.AutoSize = true;
        labelFilePath.Location = new Point(20, 25);
        labelFilePath.Name = "labelFilePath";
        labelFilePath.Size = new Size(92, 15);
        labelFilePath.TabIndex = 0;
        labelFilePath.Text = "Путь до файла:";

        textBoxFilePath.Location = new Point(130, 22);
        textBoxFilePath.Name = "textBoxFilePath";
        textBoxFilePath.ReadOnly = true;
        textBoxFilePath.Size = new Size(240, 23);
        textBoxFilePath.TabIndex = 1;

        buttonSelectFilePath.Location = new Point(378, 21);
        buttonSelectFilePath.Name = "buttonSelectFilePath";
        buttonSelectFilePath.Size = new Size(38, 25);
        buttonSelectFilePath.TabIndex = 2;
        buttonSelectFilePath.Text = "...";
        buttonSelectFilePath.UseVisualStyleBackColor = true;
        buttonSelectFilePath.Click += ButtonSelectFilePath_Click;

        labelCar.AutoSize = true;
        labelCar.Location = new Point(20, 65);
        labelCar.Name = "labelCar";
        labelCar.Size = new Size(77, 15);
        labelCar.TabIndex = 3;
        labelCar.Text = "Автомобиль:";

        comboBoxCar.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBoxCar.FormattingEnabled = true;
        comboBoxCar.Location = new Point(130, 62);
        comboBoxCar.Name = "comboBoxCar";
        comboBoxCar.Size = new Size(286, 23);
        comboBoxCar.TabIndex = 4;

        labelDateBegin.AutoSize = true;
        labelDateBegin.Location = new Point(20, 105);
        labelDateBegin.Name = "labelDateBegin";
        labelDateBegin.Size = new Size(79, 15);
        labelDateBegin.TabIndex = 5;
        labelDateBegin.Text = "Дата начала:";

        dateTimePickerDateBegin.Location = new Point(130, 102);
        dateTimePickerDateBegin.Name = "dateTimePickerDateBegin";
        dateTimePickerDateBegin.Size = new Size(286, 23);
        dateTimePickerDateBegin.TabIndex = 6;

        labelDateEnd.AutoSize = true;
        labelDateEnd.Location = new Point(20, 145);
        labelDateEnd.Name = "labelDateEnd";
        labelDateEnd.Size = new Size(73, 15);
        labelDateEnd.TabIndex = 7;
        labelDateEnd.Text = "Дата конца:";

        dateTimePickerDateEnd.Location = new Point(130, 142);
        dateTimePickerDateEnd.Name = "dateTimePickerDateEnd";
        dateTimePickerDateEnd.Size = new Size(286, 23);
        dateTimePickerDateEnd.TabIndex = 8;

        buttonMakeReport.Location = new Point(155, 185);
        buttonMakeReport.Name = "buttonMakeReport";
        buttonMakeReport.Size = new Size(130, 34);
        buttonMakeReport.TabIndex = 9;
        buttonMakeReport.Text = "Сформировать";
        buttonMakeReport.UseVisualStyleBackColor = true;
        buttonMakeReport.Click += ButtonMakeReport_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(440, 238);
        Controls.Add(buttonMakeReport);
        Controls.Add(dateTimePickerDateEnd);
        Controls.Add(labelDateEnd);
        Controls.Add(dateTimePickerDateBegin);
        Controls.Add(labelDateBegin);
        Controls.Add(comboBoxCar);
        Controls.Add(labelCar);
        Controls.Add(buttonSelectFilePath);
        Controls.Add(textBoxFilePath);
        Controls.Add(labelFilePath);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "FormCarFuelReport";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Заправки и расход ГСМ";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label labelFilePath = null!;
    private TextBox textBoxFilePath = null!;
    private Button buttonSelectFilePath = null!;
    private Label labelCar = null!;
    private ComboBox comboBoxCar = null!;
    private Label labelDateBegin = null!;
    private DateTimePicker dateTimePickerDateBegin = null!;
    private Label labelDateEnd = null!;
    private DateTimePicker dateTimePickerDateEnd = null!;
    private Button buttonMakeReport = null!;
}