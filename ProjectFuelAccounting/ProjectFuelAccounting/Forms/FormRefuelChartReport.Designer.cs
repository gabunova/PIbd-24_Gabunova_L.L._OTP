namespace ProjectFuelAccounting.Forms;

partial class FormRefuelChartReport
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
        buttonSelectFileName = new Button();
        labelFileName = new Label();
        labelDate = new Label();
        dateTimePickerDate = new DateTimePicker();
        buttonCreate = new Button();
        SuspendLayout();

        buttonSelectFileName.Location = new Point(24, 20);
        buttonSelectFileName.Name = "buttonSelectFileName";
        buttonSelectFileName.Size = new Size(100, 30);
        buttonSelectFileName.TabIndex = 0;
        buttonSelectFileName.Text = "Выбрать";
        buttonSelectFileName.UseVisualStyleBackColor = true;
        buttonSelectFileName.Click += ButtonSelectFileName_Click;

        labelFileName.AutoSize = true;
        labelFileName.Location = new Point(138, 27);
        labelFileName.Name = "labelFileName";
        labelFileName.Size = new Size(99, 15);
        labelFileName.TabIndex = 1;
        labelFileName.Text = "Файл не выбран";

        labelDate.AutoSize = true;
        labelDate.Location = new Point(24, 74);
        labelDate.Name = "labelDate";
        labelDate.Size = new Size(37, 15);
        labelDate.TabIndex = 2;
        labelDate.Text = "Дата:";

        dateTimePickerDate.Location = new Point(85, 70);
        dateTimePickerDate.Name = "dateTimePickerDate";
        dateTimePickerDate.Size = new Size(255, 23);
        dateTimePickerDate.TabIndex = 3;

        buttonCreate.Location = new Point(120, 120);
        buttonCreate.Name = "buttonCreate";
        buttonCreate.Size = new Size(130, 34);
        buttonCreate.TabIndex = 4;
        buttonCreate.Text = "Сформировать";
        buttonCreate.UseVisualStyleBackColor = true;
        buttonCreate.Click += ButtonCreate_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(370, 175);
        Controls.Add(buttonCreate);
        Controls.Add(dateTimePickerDate);
        Controls.Add(labelDate);
        Controls.Add(labelFileName);
        Controls.Add(buttonSelectFileName);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "FormRefuelChartReport";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Статистика заправок за день";
        ResumeLayout(false);
        PerformLayout();
    }

    private Button buttonSelectFileName = null!;
    private Label labelFileName = null!;
    private Label labelDate = null!;
    private DateTimePicker dateTimePickerDate = null!;
    private Button buttonCreate = null!;
}