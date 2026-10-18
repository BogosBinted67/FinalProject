using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProject.Classes
{
   public interface IFormLoading
    {
        public void GoToForm(Form form);

        public void FormClosed(object sender, FormClosedEventArgs e);
    }
}
