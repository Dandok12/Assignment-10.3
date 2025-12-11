using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Assignment_10._3
{
    public partial class Form1 : Form
    {
        private CarContext _context;
        private BindingSource _carBindingSource;

        public Form1()
        {
            InitializeComponent();

            _context = new CarContext();
            _carBindingSource = new BindingSource();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            _context.Cars.Load();


            _carBindingSource.DataSource = _context.Cars.Local.ToBindingList();


            dataGridViewCars.DataSource = _carBindingSource;
        }
        private void btnReload_Click(object sender, EventArgs e)
        {
            //Reload 
            _context.Dispose();
            _context = new CarContext();
            _context.Cars.Load();
            _carBindingSource.DataSource = _context.Cars.Local.ToBindingList();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                _context.SaveChanges();
                MessageBox.Show("Changes saved to database.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving changes: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            
            var newCar = new Car
            {
                VIN = Guid.NewGuid().ToString().Substring(0, 17), 
                Make = "NewMake",
                Model = "NewModel",
                Year = DateTime.Now.Year,
                Price = 0,
                Color = ""
            };

            _context.Cars.Add(newCar);
            _carBindingSource.ResetBindings(false);
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_carBindingSource.Current is Car currentCar)
            {
                var result = MessageBox.Show($"Delete car with VIN {currentCar.VIN}?",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    _context.Cars.Remove(currentCar);
                    _carBindingSource.RemoveCurrent();
                }
            }
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _context.Dispose();
            base.OnFormClosing(e);
        }
    }
}





