namespace RegistroDatosPersonales
{
    public partial class FrmPersonRecord : Form
    {
        public FrmPersonRecord()
        {
            InitializeComponent();
        }

        private void FrmPersonRecord_Load(object sender, EventArgs e)
        {

        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            RbFemenine.Checked = false;
            RbMasculine.Checked = false;
            TxtFirstName.Clear();
            TxtLastName.Clear();
            TxtAge.Clear();
            TxtIdentificationNumber.Clear();
            CbCivilStatus.ResetText();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            string sex = "";
            if (RbFemenine.Checked == true)
            {
                sex = RbFemenine.Text;
            }
            if (RbMasculine.Checked == true)
            {
                sex = RbMasculine.Text;
            }

            int age = int.Parse(TxtAge.Text);

            var person = new Person(sex, TxtFirstName.Text, TxtLastName.Text, age, TxtIdentificationNumber.Text, CbCivilStatus.Text);

            var personFile = new PersonFile();
            personFile.Save(person);
        }
    }
}
