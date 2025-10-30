namespace Biblio
{
    partial class Form5
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label id_ЗаписиLabel;
            System.Windows.Forms.Label id_КнигиLabel;
            System.Windows.Forms.Label дата_записиLabel;
            System.Windows.Forms.Label дата_возвратаLabel;
            System.Windows.Forms.Label id_студентаLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form5));
            this.database1DataSet = new Biblio.Database1DataSet();
            this.otchet_po_ZapisiBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.otchet_po_ZapisiTableAdapter = new Biblio.Database1DataSetTableAdapters.Otchet_po_ZapisiTableAdapter();
            this.tableAdapterManager = new Biblio.Database1DataSetTableAdapters.TableAdapterManager();
            this.otchet_po_ZapisiBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.bindingNavigatorAddNewItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorDeleteItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.otchet_po_ZapisiBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.otchet_po_ZapisiDataGridView = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.id_ЗаписиTextBox = new System.Windows.Forms.TextBox();
            this.id_КнигиTextBox = new System.Windows.Forms.TextBox();
            this.дата_записиDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.дата_возвратаDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.id_студентаTextBox = new System.Windows.Forms.TextBox();
            id_ЗаписиLabel = new System.Windows.Forms.Label();
            id_КнигиLabel = new System.Windows.Forms.Label();
            дата_записиLabel = new System.Windows.Forms.Label();
            дата_возвратаLabel = new System.Windows.Forms.Label();
            id_студентаLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.database1DataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.otchet_po_ZapisiBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.otchet_po_ZapisiBindingNavigator)).BeginInit();
            this.otchet_po_ZapisiBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.otchet_po_ZapisiDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // id_ЗаписиLabel
            // 
            id_ЗаписиLabel.AutoSize = true;
            id_ЗаписиLabel.Location = new System.Drawing.Point(32, 60);
            id_ЗаписиLabel.Name = "id_ЗаписиLabel";
            id_ЗаписиLabel.Size = new System.Drawing.Size(59, 13);
            id_ЗаписиLabel.TabIndex = 2;
            id_ЗаписиLabel.Text = "Id Записи:";
            // 
            // id_КнигиLabel
            // 
            id_КнигиLabel.AutoSize = true;
            id_КнигиLabel.Location = new System.Drawing.Point(32, 86);
            id_КнигиLabel.Name = "id_КнигиLabel";
            id_КнигиLabel.Size = new System.Drawing.Size(52, 13);
            id_КнигиLabel.TabIndex = 4;
            id_КнигиLabel.Text = "Id Книги:";
            // 
            // дата_записиLabel
            // 
            дата_записиLabel.AutoSize = true;
            дата_записиLabel.Location = new System.Drawing.Point(32, 113);
            дата_записиLabel.Name = "дата_записиLabel";
            дата_записиLabel.Size = new System.Drawing.Size(75, 13);
            дата_записиLabel.TabIndex = 6;
            дата_записиLabel.Text = "Дата записи:";
            // 
            // дата_возвратаLabel
            // 
            дата_возвратаLabel.AutoSize = true;
            дата_возвратаLabel.Location = new System.Drawing.Point(32, 139);
            дата_возвратаLabel.Name = "дата_возвратаLabel";
            дата_возвратаLabel.Size = new System.Drawing.Size(86, 13);
            дата_возвратаLabel.TabIndex = 8;
            дата_возвратаLabel.Text = "Дата возврата:";
            // 
            // id_студентаLabel
            // 
            id_студентаLabel.AutoSize = true;
            id_студентаLabel.Location = new System.Drawing.Point(32, 164);
            id_студентаLabel.Name = "id_студентаLabel";
            id_студентаLabel.Size = new System.Drawing.Size(66, 13);
            id_студентаLabel.TabIndex = 10;
            id_студентаLabel.Text = "id студента:";
            // 
            // database1DataSet
            // 
            this.database1DataSet.DataSetName = "Database1DataSet";
            this.database1DataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // otchet_po_ZapisiBindingSource
            // 
            this.otchet_po_ZapisiBindingSource.DataMember = "Otchet_po_Zapisi";
            this.otchet_po_ZapisiBindingSource.DataSource = this.database1DataSet;
            // 
            // otchet_po_ZapisiTableAdapter
            // 
            this.otchet_po_ZapisiTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.AddBooksTableAdapter = null;
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.Otchet_po_ZapisiTableAdapter = this.otchet_po_ZapisiTableAdapter;
            this.tableAdapterManager.StudentTableAdapter = null;
            this.tableAdapterManager.TableTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = Biblio.Database1DataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // otchet_po_ZapisiBindingNavigator
            // 
            this.otchet_po_ZapisiBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.otchet_po_ZapisiBindingNavigator.BindingSource = this.otchet_po_ZapisiBindingSource;
            this.otchet_po_ZapisiBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.otchet_po_ZapisiBindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.otchet_po_ZapisiBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bindingNavigatorMoveFirstItem,
            this.bindingNavigatorMovePreviousItem,
            this.bindingNavigatorSeparator,
            this.bindingNavigatorPositionItem,
            this.bindingNavigatorCountItem,
            this.bindingNavigatorSeparator1,
            this.bindingNavigatorMoveNextItem,
            this.bindingNavigatorMoveLastItem,
            this.bindingNavigatorSeparator2,
            this.bindingNavigatorAddNewItem,
            this.bindingNavigatorDeleteItem,
            this.otchet_po_ZapisiBindingNavigatorSaveItem});
            this.otchet_po_ZapisiBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.otchet_po_ZapisiBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.otchet_po_ZapisiBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.otchet_po_ZapisiBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.otchet_po_ZapisiBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.otchet_po_ZapisiBindingNavigator.Name = "otchet_po_ZapisiBindingNavigator";
            this.otchet_po_ZapisiBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.otchet_po_ZapisiBindingNavigator.Size = new System.Drawing.Size(836, 25);
            this.otchet_po_ZapisiBindingNavigator.TabIndex = 0;
            this.otchet_po_ZapisiBindingNavigator.Text = "bindingNavigator1";
            // 
            // bindingNavigatorAddNewItem
            // 
            this.bindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorAddNewItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorAddNewItem.Image")));
            this.bindingNavigatorAddNewItem.Name = "bindingNavigatorAddNewItem";
            this.bindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorAddNewItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorAddNewItem.Text = "Добавить";
            // 
            // bindingNavigatorCountItem
            // 
            this.bindingNavigatorCountItem.Name = "bindingNavigatorCountItem";
            this.bindingNavigatorCountItem.Size = new System.Drawing.Size(43, 22);
            this.bindingNavigatorCountItem.Text = "для {0}";
            this.bindingNavigatorCountItem.ToolTipText = "Общее число элементов";
            // 
            // bindingNavigatorDeleteItem
            // 
            this.bindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorDeleteItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorDeleteItem.Image")));
            this.bindingNavigatorDeleteItem.Name = "bindingNavigatorDeleteItem";
            this.bindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorDeleteItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorDeleteItem.Text = "Удалить";
            // 
            // bindingNavigatorMoveFirstItem
            // 
            this.bindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveFirstItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveFirstItem.Image")));
            this.bindingNavigatorMoveFirstItem.Name = "bindingNavigatorMoveFirstItem";
            this.bindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveFirstItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveFirstItem.Text = "Переместить в начало";
            // 
            // bindingNavigatorMovePreviousItem
            // 
            this.bindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMovePreviousItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMovePreviousItem.Image")));
            this.bindingNavigatorMovePreviousItem.Name = "bindingNavigatorMovePreviousItem";
            this.bindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMovePreviousItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMovePreviousItem.Text = "Переместить назад";
            // 
            // bindingNavigatorSeparator
            // 
            this.bindingNavigatorSeparator.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorPositionItem
            // 
            this.bindingNavigatorPositionItem.AccessibleName = "Положение";
            this.bindingNavigatorPositionItem.AutoSize = false;
            this.bindingNavigatorPositionItem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.bindingNavigatorPositionItem.Name = "bindingNavigatorPositionItem";
            this.bindingNavigatorPositionItem.Size = new System.Drawing.Size(50, 23);
            this.bindingNavigatorPositionItem.Text = "0";
            this.bindingNavigatorPositionItem.ToolTipText = "Текущее положение";
            // 
            // bindingNavigatorSeparator1
            // 
            this.bindingNavigatorSeparator1.Name = "bindingNavigatorSeparator1";
            this.bindingNavigatorSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorMoveNextItem
            // 
            this.bindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveNextItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveNextItem.Image")));
            this.bindingNavigatorMoveNextItem.Name = "bindingNavigatorMoveNextItem";
            this.bindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveNextItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveNextItem.Text = "Переместить вперед";
            // 
            // bindingNavigatorMoveLastItem
            // 
            this.bindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveLastItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveLastItem.Image")));
            this.bindingNavigatorMoveLastItem.Name = "bindingNavigatorMoveLastItem";
            this.bindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveLastItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveLastItem.Text = "Переместить в конец";
            // 
            // bindingNavigatorSeparator2
            // 
            this.bindingNavigatorSeparator2.Name = "bindingNavigatorSeparator2";
            this.bindingNavigatorSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // otchet_po_ZapisiBindingNavigatorSaveItem
            // 
            this.otchet_po_ZapisiBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.otchet_po_ZapisiBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("otchet_po_ZapisiBindingNavigatorSaveItem.Image")));
            this.otchet_po_ZapisiBindingNavigatorSaveItem.Name = "otchet_po_ZapisiBindingNavigatorSaveItem";
            this.otchet_po_ZapisiBindingNavigatorSaveItem.Size = new System.Drawing.Size(23, 22);
            this.otchet_po_ZapisiBindingNavigatorSaveItem.Text = "Сохранить данные";
            this.otchet_po_ZapisiBindingNavigatorSaveItem.Click += new System.EventHandler(this.otchet_po_ZapisiBindingNavigatorSaveItem_Click);
            // 
            // otchet_po_ZapisiDataGridView
            // 
            this.otchet_po_ZapisiDataGridView.AutoGenerateColumns = false;
            this.otchet_po_ZapisiDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.otchet_po_ZapisiDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5});
            this.otchet_po_ZapisiDataGridView.DataSource = this.otchet_po_ZapisiBindingSource;
            this.otchet_po_ZapisiDataGridView.Location = new System.Drawing.Point(22, 218);
            this.otchet_po_ZapisiDataGridView.Name = "otchet_po_ZapisiDataGridView";
            this.otchet_po_ZapisiDataGridView.Size = new System.Drawing.Size(785, 220);
            this.otchet_po_ZapisiDataGridView.TabIndex = 1;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "Id_Записи";
            this.dataGridViewTextBoxColumn1.HeaderText = "Id_Записи";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "Id_Книги";
            this.dataGridViewTextBoxColumn2.HeaderText = "Id_Книги";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "Дата_записи";
            this.dataGridViewTextBoxColumn3.HeaderText = "Дата_записи";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "Дата_возврата";
            this.dataGridViewTextBoxColumn4.HeaderText = "Дата_возврата";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "id_студента";
            this.dataGridViewTextBoxColumn5.HeaderText = "id_студента";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            // 
            // id_ЗаписиTextBox
            // 
            this.id_ЗаписиTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.otchet_po_ZapisiBindingSource, "Id_Записи", true));
            this.id_ЗаписиTextBox.Location = new System.Drawing.Point(124, 57);
            this.id_ЗаписиTextBox.Name = "id_ЗаписиTextBox";
            this.id_ЗаписиTextBox.Size = new System.Drawing.Size(200, 20);
            this.id_ЗаписиTextBox.TabIndex = 3;
            // 
            // id_КнигиTextBox
            // 
            this.id_КнигиTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.otchet_po_ZapisiBindingSource, "Id_Книги", true));
            this.id_КнигиTextBox.Location = new System.Drawing.Point(124, 83);
            this.id_КнигиTextBox.Name = "id_КнигиTextBox";
            this.id_КнигиTextBox.Size = new System.Drawing.Size(200, 20);
            this.id_КнигиTextBox.TabIndex = 5;
            // 
            // дата_записиDateTimePicker
            // 
            this.дата_записиDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.otchet_po_ZapisiBindingSource, "Дата_записи", true));
            this.дата_записиDateTimePicker.Location = new System.Drawing.Point(124, 109);
            this.дата_записиDateTimePicker.Name = "дата_записиDateTimePicker";
            this.дата_записиDateTimePicker.Size = new System.Drawing.Size(200, 20);
            this.дата_записиDateTimePicker.TabIndex = 7;
            // 
            // дата_возвратаDateTimePicker
            // 
            this.дата_возвратаDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.otchet_po_ZapisiBindingSource, "Дата_возврата", true));
            this.дата_возвратаDateTimePicker.Location = new System.Drawing.Point(124, 135);
            this.дата_возвратаDateTimePicker.Name = "дата_возвратаDateTimePicker";
            this.дата_возвратаDateTimePicker.Size = new System.Drawing.Size(200, 20);
            this.дата_возвратаDateTimePicker.TabIndex = 9;
            // 
            // id_студентаTextBox
            // 
            this.id_студентаTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.otchet_po_ZapisiBindingSource, "id_студента", true));
            this.id_студентаTextBox.Location = new System.Drawing.Point(124, 161);
            this.id_студентаTextBox.Name = "id_студентаTextBox";
            this.id_студентаTextBox.Size = new System.Drawing.Size(200, 20);
            this.id_студентаTextBox.TabIndex = 11;
            // 
            // Form5
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(836, 458);
            this.Controls.Add(id_ЗаписиLabel);
            this.Controls.Add(this.id_ЗаписиTextBox);
            this.Controls.Add(id_КнигиLabel);
            this.Controls.Add(this.id_КнигиTextBox);
            this.Controls.Add(дата_записиLabel);
            this.Controls.Add(this.дата_записиDateTimePicker);
            this.Controls.Add(дата_возвратаLabel);
            this.Controls.Add(this.дата_возвратаDateTimePicker);
            this.Controls.Add(id_студентаLabel);
            this.Controls.Add(this.id_студентаTextBox);
            this.Controls.Add(this.otchet_po_ZapisiDataGridView);
            this.Controls.Add(this.otchet_po_ZapisiBindingNavigator);
            this.Name = "Form5";
            this.Text = "Отчет";
            this.Load += new System.EventHandler(this.Form5_Load);
            ((System.ComponentModel.ISupportInitialize)(this.database1DataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.otchet_po_ZapisiBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.otchet_po_ZapisiBindingNavigator)).EndInit();
            this.otchet_po_ZapisiBindingNavigator.ResumeLayout(false);
            this.otchet_po_ZapisiBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.otchet_po_ZapisiDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Database1DataSet database1DataSet;
        private System.Windows.Forms.BindingSource otchet_po_ZapisiBindingSource;
        private Database1DataSetTableAdapters.Otchet_po_ZapisiTableAdapter otchet_po_ZapisiTableAdapter;
        private Database1DataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator otchet_po_ZapisiBindingNavigator;
        private System.Windows.Forms.ToolStripButton bindingNavigatorAddNewItem;
        private System.Windows.Forms.ToolStripLabel bindingNavigatorCountItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorDeleteItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveFirstItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMovePreviousItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator;
        private System.Windows.Forms.ToolStripTextBox bindingNavigatorPositionItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator1;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveNextItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveLastItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator2;
        private System.Windows.Forms.ToolStripButton otchet_po_ZapisiBindingNavigatorSaveItem;
        private System.Windows.Forms.DataGridView otchet_po_ZapisiDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.TextBox id_ЗаписиTextBox;
        private System.Windows.Forms.TextBox id_КнигиTextBox;
        private System.Windows.Forms.DateTimePicker дата_записиDateTimePicker;
        private System.Windows.Forms.DateTimePicker дата_возвратаDateTimePicker;
        private System.Windows.Forms.TextBox id_студентаTextBox;
    }
}