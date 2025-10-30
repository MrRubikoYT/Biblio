namespace Biblio
{
    partial class Form4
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
            System.Windows.Forms.Label id_BooksLabel;
            System.Windows.Forms.Label названиеLabel;
            System.Windows.Forms.Label колво_страницLabel;
            System.Windows.Forms.Label авторLabel;
            System.Windows.Forms.Label жанрLabel;
            System.Windows.Forms.Label дата_добавленияLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form4));
            this.database1DataSet = new Biblio.Database1DataSet();
            this.addBooksBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.addBooksTableAdapter = new Biblio.Database1DataSetTableAdapters.AddBooksTableAdapter();
            this.tableAdapterManager = new Biblio.Database1DataSetTableAdapters.TableAdapterManager();
            this.addBooksBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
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
            this.addBooksBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.addBooksDataGridView = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.id_BooksTextBox = new System.Windows.Forms.TextBox();
            this.названиеTextBox = new System.Windows.Forms.TextBox();
            this.колво_страницTextBox = new System.Windows.Forms.TextBox();
            this.авторTextBox = new System.Windows.Forms.TextBox();
            this.жанрTextBox = new System.Windows.Forms.TextBox();
            this.дата_добавленияDateTimePicker = new System.Windows.Forms.DateTimePicker();
            id_BooksLabel = new System.Windows.Forms.Label();
            названиеLabel = new System.Windows.Forms.Label();
            колво_страницLabel = new System.Windows.Forms.Label();
            авторLabel = new System.Windows.Forms.Label();
            жанрLabel = new System.Windows.Forms.Label();
            дата_добавленияLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.database1DataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.addBooksBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.addBooksBindingNavigator)).BeginInit();
            this.addBooksBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.addBooksDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // id_BooksLabel
            // 
            id_BooksLabel.AutoSize = true;
            id_BooksLabel.Location = new System.Drawing.Point(12, 38);
            id_BooksLabel.Name = "id_BooksLabel";
            id_BooksLabel.Size = new System.Drawing.Size(52, 13);
            id_BooksLabel.TabIndex = 2;
            id_BooksLabel.Text = "Id Books:";
            // 
            // названиеLabel
            // 
            названиеLabel.AutoSize = true;
            названиеLabel.Location = new System.Drawing.Point(12, 64);
            названиеLabel.Name = "названиеLabel";
            названиеLabel.Size = new System.Drawing.Size(60, 13);
            названиеLabel.TabIndex = 4;
            названиеLabel.Text = "Название:";
            // 
            // колво_страницLabel
            // 
            колво_страницLabel.AutoSize = true;
            колво_страницLabel.Location = new System.Drawing.Point(12, 90);
            колво_страницLabel.Name = "колво_страницLabel";
            колво_страницLabel.Size = new System.Drawing.Size(85, 13);
            колво_страницLabel.TabIndex = 6;
            колво_страницLabel.Text = "Колво страниц:";
            // 
            // авторLabel
            // 
            авторLabel.AutoSize = true;
            авторLabel.Location = new System.Drawing.Point(12, 116);
            авторLabel.Name = "авторLabel";
            авторLabel.Size = new System.Drawing.Size(40, 13);
            авторLabel.TabIndex = 8;
            авторLabel.Text = "Автор:";
            // 
            // жанрLabel
            // 
            жанрLabel.AutoSize = true;
            жанрLabel.Location = new System.Drawing.Point(12, 142);
            жанрLabel.Name = "жанрLabel";
            жанрLabel.Size = new System.Drawing.Size(39, 13);
            жанрLabel.TabIndex = 10;
            жанрLabel.Text = "Жанр:";
            // 
            // дата_добавленияLabel
            // 
            дата_добавленияLabel.AutoSize = true;
            дата_добавленияLabel.Location = new System.Drawing.Point(12, 169);
            дата_добавленияLabel.Name = "дата_добавленияLabel";
            дата_добавленияLabel.Size = new System.Drawing.Size(99, 13);
            дата_добавленияLabel.TabIndex = 12;
            дата_добавленияLabel.Text = "Дата добавления:";
            // 
            // database1DataSet
            // 
            this.database1DataSet.DataSetName = "Database1DataSet";
            this.database1DataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // addBooksBindingSource
            // 
            this.addBooksBindingSource.DataMember = "AddBooks";
            this.addBooksBindingSource.DataSource = this.database1DataSet;
            // 
            // addBooksTableAdapter
            // 
            this.addBooksTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.AddBooksTableAdapter = this.addBooksTableAdapter;
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.Otchet_po_ZapisiTableAdapter = null;
            this.tableAdapterManager.StudentTableAdapter = null;
            this.tableAdapterManager.TableTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = Biblio.Database1DataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // addBooksBindingNavigator
            // 
            this.addBooksBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.addBooksBindingNavigator.BindingSource = this.addBooksBindingSource;
            this.addBooksBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.addBooksBindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.addBooksBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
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
            this.addBooksBindingNavigatorSaveItem});
            this.addBooksBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.addBooksBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.addBooksBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.addBooksBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.addBooksBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.addBooksBindingNavigator.Name = "addBooksBindingNavigator";
            this.addBooksBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.addBooksBindingNavigator.Size = new System.Drawing.Size(754, 25);
            this.addBooksBindingNavigator.TabIndex = 0;
            this.addBooksBindingNavigator.Text = "bindingNavigator1";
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
            // addBooksBindingNavigatorSaveItem
            // 
            this.addBooksBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.addBooksBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("addBooksBindingNavigatorSaveItem.Image")));
            this.addBooksBindingNavigatorSaveItem.Name = "addBooksBindingNavigatorSaveItem";
            this.addBooksBindingNavigatorSaveItem.Size = new System.Drawing.Size(23, 22);
            this.addBooksBindingNavigatorSaveItem.Text = "Сохранить данные";
            this.addBooksBindingNavigatorSaveItem.Click += new System.EventHandler(this.addBooksBindingNavigatorSaveItem_Click);
            // 
            // addBooksDataGridView
            // 
            this.addBooksDataGridView.AutoGenerateColumns = false;
            this.addBooksDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.addBooksDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6});
            this.addBooksDataGridView.DataSource = this.addBooksBindingSource;
            this.addBooksDataGridView.Location = new System.Drawing.Point(12, 191);
            this.addBooksDataGridView.Name = "addBooksDataGridView";
            this.addBooksDataGridView.Size = new System.Drawing.Size(722, 220);
            this.addBooksDataGridView.TabIndex = 1;
            this.addBooksDataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.addBooksDataGridView_CellContentClick);
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "Id_Books";
            this.dataGridViewTextBoxColumn1.HeaderText = "Id_Books";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "Название";
            this.dataGridViewTextBoxColumn2.HeaderText = "Название";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "Колво_страниц";
            this.dataGridViewTextBoxColumn3.HeaderText = "Колво_страниц";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "Автор";
            this.dataGridViewTextBoxColumn4.HeaderText = "Автор";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "Жанр";
            this.dataGridViewTextBoxColumn5.HeaderText = "Жанр";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.DataPropertyName = "Дата_добавления";
            this.dataGridViewTextBoxColumn6.HeaderText = "Дата_добавления";
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            // 
            // id_BooksTextBox
            // 
            this.id_BooksTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.addBooksBindingSource, "Id_Books", true));
            this.id_BooksTextBox.Location = new System.Drawing.Point(117, 35);
            this.id_BooksTextBox.Name = "id_BooksTextBox";
            this.id_BooksTextBox.Size = new System.Drawing.Size(200, 20);
            this.id_BooksTextBox.TabIndex = 3;
            // 
            // названиеTextBox
            // 
            this.названиеTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.addBooksBindingSource, "Название", true));
            this.названиеTextBox.Location = new System.Drawing.Point(117, 61);
            this.названиеTextBox.Name = "названиеTextBox";
            this.названиеTextBox.Size = new System.Drawing.Size(200, 20);
            this.названиеTextBox.TabIndex = 5;
            // 
            // колво_страницTextBox
            // 
            this.колво_страницTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.addBooksBindingSource, "Колво_страниц", true));
            this.колво_страницTextBox.Location = new System.Drawing.Point(117, 87);
            this.колво_страницTextBox.Name = "колво_страницTextBox";
            this.колво_страницTextBox.Size = new System.Drawing.Size(200, 20);
            this.колво_страницTextBox.TabIndex = 7;
            // 
            // авторTextBox
            // 
            this.авторTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.addBooksBindingSource, "Автор", true));
            this.авторTextBox.Location = new System.Drawing.Point(117, 113);
            this.авторTextBox.Name = "авторTextBox";
            this.авторTextBox.Size = new System.Drawing.Size(200, 20);
            this.авторTextBox.TabIndex = 9;
            // 
            // жанрTextBox
            // 
            this.жанрTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.addBooksBindingSource, "Жанр", true));
            this.жанрTextBox.Location = new System.Drawing.Point(117, 139);
            this.жанрTextBox.Name = "жанрTextBox";
            this.жанрTextBox.Size = new System.Drawing.Size(200, 20);
            this.жанрTextBox.TabIndex = 11;
            // 
            // дата_добавленияDateTimePicker
            // 
            this.дата_добавленияDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.addBooksBindingSource, "Дата_добавления", true));
            this.дата_добавленияDateTimePicker.Location = new System.Drawing.Point(117, 165);
            this.дата_добавленияDateTimePicker.Name = "дата_добавленияDateTimePicker";
            this.дата_добавленияDateTimePicker.Size = new System.Drawing.Size(200, 20);
            this.дата_добавленияDateTimePicker.TabIndex = 13;
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(754, 417);
            this.Controls.Add(id_BooksLabel);
            this.Controls.Add(this.id_BooksTextBox);
            this.Controls.Add(названиеLabel);
            this.Controls.Add(this.названиеTextBox);
            this.Controls.Add(колво_страницLabel);
            this.Controls.Add(this.колво_страницTextBox);
            this.Controls.Add(авторLabel);
            this.Controls.Add(this.авторTextBox);
            this.Controls.Add(жанрLabel);
            this.Controls.Add(this.жанрTextBox);
            this.Controls.Add(дата_добавленияLabel);
            this.Controls.Add(this.дата_добавленияDateTimePicker);
            this.Controls.Add(this.addBooksDataGridView);
            this.Controls.Add(this.addBooksBindingNavigator);
            this.Name = "Form4";
            this.Text = "Книги";
            this.Load += new System.EventHandler(this.Form4_Load);
            ((System.ComponentModel.ISupportInitialize)(this.database1DataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.addBooksBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.addBooksBindingNavigator)).EndInit();
            this.addBooksBindingNavigator.ResumeLayout(false);
            this.addBooksBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.addBooksDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Database1DataSet database1DataSet;
        private System.Windows.Forms.BindingSource addBooksBindingSource;
        private Database1DataSetTableAdapters.AddBooksTableAdapter addBooksTableAdapter;
        private Database1DataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator addBooksBindingNavigator;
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
        private System.Windows.Forms.ToolStripButton addBooksBindingNavigatorSaveItem;
        private System.Windows.Forms.DataGridView addBooksDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.TextBox id_BooksTextBox;
        private System.Windows.Forms.TextBox названиеTextBox;
        private System.Windows.Forms.TextBox колво_страницTextBox;
        private System.Windows.Forms.TextBox авторTextBox;
        private System.Windows.Forms.TextBox жанрTextBox;
        private System.Windows.Forms.DateTimePicker дата_добавленияDateTimePicker;
    }
}