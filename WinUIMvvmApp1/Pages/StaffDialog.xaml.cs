using Microsoft.UI.Xaml.Controls;
using WinUIMvvmApp1.Models;

namespace WinUIMvvmApp1.Pages
{
    public sealed partial class StaffDialog : ContentDialog
    {
        private readonly StaffMember _staff;

        public StaffMember? Result { get; private set; }

        public StaffDialog(StaffMember? existing = null)
        {
            this.InitializeComponent();
            _staff = existing ?? new StaffMember();

            StaffCodeBox.Text = _staff.StaffCode;
            FullNameBox.Text = _staff.FullName;
            ContactNumberBox.Text = _staff.ContactNumber ?? "";
            ShiftBox.Text = _staff.AssignedShift ?? "";
            RoleBox.Text = _staff.Role ?? "";
            ActiveToggle.IsOn = _staff.Status == "active";

            this.PrimaryButtonClick += OnPrimaryButtonClick;
        }

        private void OnPrimaryButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
        {
            var staffCode = StaffCodeBox.Text.Trim();
            var fullName = FullNameBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(staffCode) || string.IsNullOrWhiteSpace(fullName))
            {
                ErrorText.Text = "Staff Code and Full Name are required.";
                ErrorText.Visibility = Microsoft.UI.Xaml.Visibility.Visible;
                args.Cancel = true;
                return;
            }

            _staff.StaffCode = staffCode;
            _staff.FullName = fullName;
            _staff.ContactNumber = string.IsNullOrWhiteSpace(ContactNumberBox.Text) ? null : ContactNumberBox.Text.Trim();
            _staff.AssignedShift = string.IsNullOrWhiteSpace(ShiftBox.Text) ? null : ShiftBox.Text.Trim();
            _staff.Role = string.IsNullOrWhiteSpace(RoleBox.Text) ? null : RoleBox.Text.Trim();
            _staff.Status = ActiveToggle.IsOn ? "active" : "inactive";

            Result = _staff;
        }
    }
}