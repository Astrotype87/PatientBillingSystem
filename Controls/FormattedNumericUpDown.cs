using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PatientBillingSystem.Controls
{
    public class FormattedNumericUpDown : NumericUpDown
    {
        public int ZeroPadding
        {
            get => zeroPadding;
            set => zeroPadding = Math.Max(0, value);
        }

        private int zeroPadding;

        protected override void UpdateEditText()
        {
            this.Text = this.Value.ToString().PadLeft(ZeroPadding, '0');
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            this.Text = this.Value.ToString().PadLeft(ZeroPadding, '0');
        }
    }
}
