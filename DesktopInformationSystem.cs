using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace EducationCentre.DesktopInformationSystem
{
    // section 1

    /// <summary>
    /// A tiny "design system" for the whole application: one place that
    /// defines the colour palette and the fonts used everywhere. Every form
    /// in the project pulls its colours/fonts from here instead of hard
    /// coding them, which is what gives the finished application a
    /// consistent, professional look rather than the plain grey default
    /// WinForms style.
    /// </summary>
    public static class AppTheme
    {
        // ---- Palette (a calm navy / blue business theme) ----
        public static readonly Color Primary = Color.FromArgb(26, 42, 68);      // dark navy - header/menu
        public static readonly Color PrimaryLight = Color.FromArgb(38, 58, 92); // slightly lighter navy
        public static readonly Color Accent = Color.FromArgb(41, 128, 185);     // blue - links/selection
        public static readonly Color Success = Color.FromArgb(39, 174, 96);     // green - Add/Save
        public static readonly Color SuccessDark = Color.FromArgb(30, 140, 78);
        public static readonly Color Danger = Color.FromArgb(220, 76, 60);      // red - Delete
        public static readonly Color DangerDark = Color.FromArgb(185, 55, 45);
        public static readonly Color Neutral = Color.FromArgb(108, 122, 137);   // grey - Cancel/secondary
        public static readonly Color NeutralDark = Color.FromArgb(84, 96, 110);
        public static readonly Color Background = Color.FromArgb(244, 246, 249);
        public static readonly Color CardBackground = Color.White;
        public static readonly Color Border = Color.FromArgb(219, 223, 228);
        public static readonly Color TextMuted = Color.FromArgb(120, 130, 140);

        // ---- Fonts (Segoe UI is the standard modern Windows UI font) ----
        public static readonly Font TitleFont = new Font("Segoe UI", 15.5F, FontStyle.Bold);
        public static readonly Font SubTitleFont = new Font("Segoe UI", 9F, FontStyle.Regular);
        public static readonly Font BodyFont = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        public static readonly Font BoldBodyFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        public static readonly Font ButtonFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        public static readonly Font DialogHeaderFont = new Font("Segoe UI", 12F, FontStyle.Bold);

        /// <summary>
        /// Applies a consistent "flat, modern" look to a Button: no visible
        /// border, solid background colour and white bold text. Used for
        /// every action button in the application so they all match.
        /// </summary>
        public static void StyleActionButton(Button button, Color backColor, Color hoverColor)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = hoverColor;
            button.BackColor = backColor;
            button.ForeColor = Color.White;
            button.Font = ButtonFont;
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
        }
    }

    /// <summary>
    /// Custom colour table for the MenuStrip so the top-level menu bar
    /// matches the navy theme instead of the plain grey Windows default.
    /// Only the colours actually used by the renderer are overridden.
    /// </summary>
    public class ThemedMenuColors : ProfessionalColorTable
    {
        public override Color MenuStripGradientBegin { get { return AppTheme.Primary; } }
        public override Color MenuStripGradientEnd { get { return AppTheme.Primary; } }
        public override Color MenuItemSelected { get { return AppTheme.Accent; } }
        public override Color MenuItemSelectedGradientBegin { get { return AppTheme.Accent; } }
        public override Color MenuItemSelectedGradientEnd { get { return AppTheme.Accent; } }
        public override Color MenuItemPressedGradientBegin { get { return AppTheme.Accent; } }
        public override Color MenuItemPressedGradientEnd { get { return AppTheme.Accent; } }
        public override Color MenuBorder { get { return AppTheme.Primary; } }
        public override Color MenuItemBorder { get { return AppTheme.Accent; } }
        public override Color ImageMarginGradientBegin { get { return AppTheme.Primary; } }
        public override Color ImageMarginGradientMiddle { get { return AppTheme.Primary; } }
        public override Color ImageMarginGradientEnd { get { return AppTheme.Primary; } }
        public override Color ToolStripDropDownBackground { get { return Color.White; } }
    }

    // section 2

    /// <summary>
    /// Abstract base class that represents any person known to the education
    /// centre system (a Teacher, an Admin staff member or a Student).
    ///
    /// This class demonstrates ENCAPSULATION: the internal fields are kept
    /// private and can only be changed through public properties, which in
    /// turn validate the data before accepting it (e.g. a name cannot be
    /// left blank). This protects the object from being put into an invalid
    /// state by outside code.
    ///
    /// It also forms the root of the INHERITANCE hierarchy used by the
    /// system: Teacher, Admin and Student all derive from Person and reuse
    /// (rather than duplicate) the common fields Name, Telephone, Email and
    /// Role.
    /// </summary>
    public abstract class Person
    {
        // ---- Private backing fields (encapsulated - not accessible outside) ----
        private string _name;
        private string _telephone;
        private string _email;
        private readonly string _role;

        // ---- Public properties with validation performed inside the setter ----
        // This is the encapsulation mechanism: callers can only assign a new
        // value through the property, and the property enforces the rule
        // that none of these fields may be empty.
        public string Name
        {
            get { return _name; }
            set { _name = ValidateNotEmpty(value, "Name"); }
        }

        public string Telephone
        {
            get { return _telephone; }
            set { _telephone = ValidateNotEmpty(value, "Telephone"); }
        }

        public string Email
        {
            get { return _email; }
            set { _email = ValidateNotEmpty(value, "Email"); }
        }

        // Role is set once by the derived class constructor (a Teacher is
        // always "Teacher", an Admin is always "Admin", etc.) and is exposed
        // as a read-only property, so outside code cannot accidentally
        // change what "type" of person a record represents.
        public string Role
        {
            get { return _role; }
        }

        /// <summary>
        /// Protected constructor - can only be called by derived classes
        /// (Teacher, Admin, Student), which is exactly how it should be
        /// since Person itself is never instantiated directly (it is
        /// abstract).
        /// </summary>
        protected Person(string name, string telephone, string email, string role)
        {
            Name = name;             // goes through the validating setter
            Telephone = telephone;   // goes through the validating setter
            Email = email;           // goes through the validating setter
            _role = role;
        }

        /// <summary>
        /// Small private helper used by every property setter above to make
        /// sure a value is not null/blank before it is stored. Throws an
        /// exception with a clear message if validation fails, which the UI
        /// layer catches and shows to the user via a MessageBox.
        /// </summary>
        private static string ValidateNotEmpty(string value, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException(fieldName + " cannot be empty.");
            }
            return value.Trim();
        }

        // --------------------------------------------------------------
        // POLYMORPHISM: the two members below are declared "abstract" in
        // this base class and are given a different implementation in
        // every derived class. Code that only knows it is holding a
        // "Person" can still call GetSpecificInfo() and automatically get
        // the correct, role-specific behaviour at run time.
        // --------------------------------------------------------------

        /// <summary>
        /// Returns a short, human-readable summary of the fields that are
        /// specific to the concrete type (Teacher / Admin / Student).
        /// Overridden differently by every derived class -> polymorphism.
        /// </summary>
        public abstract string GetSpecificInfo();

        /// <summary>
        /// Returns the role-specific field values as a Name/Value dictionary
        /// so that the edit form can pre-populate its role-specific text
        /// boxes without needing to know the concrete type in advance.
        /// </summary>
        public abstract Dictionary<string, string> GetSpecificFieldValues();

        /// <summary>
        /// Base class also overrides ToString() (polymorphism applied to a
        /// method inherited from System.Object) so that printing/displaying
        /// a Person anywhere in the program automatically shows something
        /// sensible.
        /// </summary>
        public override string ToString()
        {
            return string.Format("{0} ({1})", Name, Role);
        }
    }

    /// <summary>
    /// Represents a member of the Teaching Staff.
    /// Adds Salary and the names of the two subjects taught, on top of the
    /// common Person data.
    /// </summary>
    public class Teacher : Person
    {
        private decimal _salary;
        private string _subject1;
        private string _subject2;

        public decimal Salary
        {
            get { return _salary; }
            set
            {
                // Encapsulation: a teacher's salary can never be negative.
                if (value < 0)
                {
                    throw new ArgumentException("Salary cannot be negative.");
                }
                _salary = value;
            }
        }

        public string Subject1
        {
            get { return _subject1; }
            set { _subject1 = string.IsNullOrWhiteSpace(value) ? "" : value.Trim(); }
        }

        public string Subject2
        {
            get { return _subject2; }
            set { _subject2 = string.IsNullOrWhiteSpace(value) ? "" : value.Trim(); }
        }

        public Teacher(string name, string telephone, string email,
                        decimal salary, string subject1, string subject2)
            // "Teacher" is passed up to the base constructor as the fixed role.
            : base(name, telephone, email, "Teacher")
        {
            Salary = salary;
            Subject1 = subject1;
            Subject2 = subject2;
        }

        // Polymorphic override: describes exactly what a Teacher record
        // looks like, different from what Admin/Student show.
        public override string GetSpecificInfo()
        {
            return string.Format("Salary: {0:C} | Subjects: {1}, {2}",
                                  Salary, Subject1, Subject2);
        }

        public override Dictionary<string, string> GetSpecificFieldValues()
        {
            return new Dictionary<string, string>
            {
                { "Salary", Salary.ToString() },
                { "Subject1", Subject1 },
                { "Subject2", Subject2 }
            };
        }
    }

    /// <summary>
    /// Represents an Administration staff member.
    /// Adds Salary, whether the person is Full-time/Part-time, and their
    /// weekly working hours.
    /// </summary>
    public class Admin : Person
    {
        private decimal _salary;
        private string _employmentType; // "Full-time" or "Part-time"
        private double _workingHours;

        public decimal Salary
        {
            get { return _salary; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Salary cannot be negative.");
                }
                _salary = value;
            }
        }

        public string EmploymentType
        {
            get { return _employmentType; }
            set { _employmentType = string.IsNullOrWhiteSpace(value) ? "Full-time" : value.Trim(); }
        }

        public double WorkingHours
        {
            get { return _workingHours; }
            set
            {
                if (value < 0 || value > 168) // cannot exceed hours in a week
                {
                    throw new ArgumentException("Working hours must be between 0 and 168.");
                }
                _workingHours = value;
            }
        }

        public Admin(string name, string telephone, string email,
                     decimal salary, string employmentType, double workingHours)
            : base(name, telephone, email, "Admin")
        {
            Salary = salary;
            EmploymentType = employmentType;
            WorkingHours = workingHours;
        }

        public override string GetSpecificInfo()
        {
            return string.Format("Salary: {0:C} | {1} | {2}h/week",
                                  Salary, EmploymentType, WorkingHours);
        }

        public override Dictionary<string, string> GetSpecificFieldValues()
        {
            return new Dictionary<string, string>
            {
                { "Salary", Salary.ToString() },
                { "EmploymentType", EmploymentType },
                { "WorkingHours", WorkingHours.ToString() }
            };
        }
    }

    /// <summary>
    /// Represents a Student. Adds the names of the three subjects the
    /// student is enrolled in, on top of the common Person data.
    /// </summary>
    public class Student : Person
    {
        private string _subject1;
        private string _subject2;
        private string _subject3;

        public string Subject1
        {
            get { return _subject1; }
            set { _subject1 = string.IsNullOrWhiteSpace(value) ? "" : value.Trim(); }
        }

        public string Subject2
        {
            get { return _subject2; }
            set { _subject2 = string.IsNullOrWhiteSpace(value) ? "" : value.Trim(); }
        }

        public string Subject3
        {
            get { return _subject3; }
            set { _subject3 = string.IsNullOrWhiteSpace(value) ? "" : value.Trim(); }
        }

        public Student(string name, string telephone, string email,
                        string subject1, string subject2, string subject3)
            : base(name, telephone, email, "Student")
        {
            Subject1 = subject1;
            Subject2 = subject2;
            Subject3 = subject3;
        }

        public override string GetSpecificInfo()
        {
            return string.Format("Subjects: {0}, {1}, {2}", Subject1, Subject2, Subject3);
        }

        public override Dictionary<string, string> GetSpecificFieldValues()
        {
            return new Dictionary<string, string>
            {
                { "Subject1", Subject1 },
                { "Subject2", Subject2 },
                { "Subject3", Subject3 }
            };
        }
    }

    // section 3

    /// <summary>
    /// A single reusable dialog form used for BOTH adding a brand new record
    /// and editing an existing one. Every control on this form is created
    /// in code inside the constructor (no Windows Forms Designer file and
    /// nothing dragged from the Toolbox), which is why the whole project can
    /// live inside one .cs file. The visual style (colours/fonts) is pulled
    /// from AppTheme so it matches the rest of the application.
    /// </summary>
    public class PersonEditForm : Form
    {
        // ---- Common controls (Name / Telephone / Email / Role) ----
        private ComboBox cboRole;
        private TextBox txtName;
        private TextBox txtTelephone;
        private TextBox txtEmail;

        // ---- Role specific panels: only one is visible at a time ----
        private Panel pnlTeacher;
        private TextBox txtTeacherSalary;
        private TextBox txtTeacherSubject1;
        private TextBox txtTeacherSubject2;

        private Panel pnlAdmin;
        private TextBox txtAdminSalary;
        private ComboBox cboAdminEmploymentType;
        private TextBox txtAdminWorkingHours;

        private Panel pnlStudent;
        private TextBox txtStudentSubject1;
        private TextBox txtStudentSubject2;
        private TextBox txtStudentSubject3;

        private Panel pnlHeader;      // coloured banner across the top of the dialog
        private Label lblHeaderTitle; // dynamic title, e.g. "Add New Record"
        private Panel pnlSpecificCard; // light card that frames the role-specific fields

        private Button btnSave;
        private Button btnCancel;

        // The Person object being edited (null when adding a new record).
        private readonly Person _personBeingEdited;

        /// <summary>
        /// The record produced (Add) or updated (Edit) once the user clicks
        /// Save. MainForm reads this after the dialog closes with
        /// DialogResult.OK.
        /// </summary>
        public Person ResultPerson { get; private set; }

        /// <summary>
        /// Constructor used for ADDING a new record - no existing Person is
        /// supplied, so personToEdit is null.
        /// </summary>
        public PersonEditForm() : this(null) { }

        /// <summary>
        /// Constructor used for both Add (personToEdit == null) and
        /// Edit (personToEdit holds the record to change).
        /// </summary>
        public PersonEditForm(Person personToEdit)
        {
            _personBeingEdited = personToEdit;
            BuildLayout();               // create every control in code
            WireUpEvents();              // hook up event handlers

            if (_personBeingEdited != null)
            {
                lblHeaderTitle.Text = "Edit Record";
                LoadExistingPersonIntoForm(_personBeingEdited);
            }
            else
            {
                lblHeaderTitle.Text = "Add New Record";
                // Default state for a brand-new record: show the Teacher panel.
                ShowPanelForRole("Teacher");
            }
        }

        /// <summary>
        /// Builds every control on the form purely through code. Positions
        /// use simple fixed coordinates, which keeps the layout code short
        /// and easy to follow. Colours and fonts come from AppTheme so this
        /// dialog visually matches the main window.
        /// </summary>
        private void BuildLayout()
        {
            Text = "Person Record";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = AppTheme.CardBackground;
            Font = AppTheme.BodyFont;
            ClientSize = new Size(420, 430);

            // ---------------- Coloured header banner ----------------
            // Purely decorative, but it is what makes the dialog feel like
            // part of a designed product rather than a bare default form.
            pnlHeader = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = AppTheme.Primary };
            lblHeaderTitle = new Label
            {
                Text = "Record",
                Font = AppTheme.DialogHeaderFont,
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 15)
            };
            pnlHeader.Controls.Add(lblHeaderTitle);

            // Role selector - DropDownList style means the user can only pick
            // one of the three predefined roles, they cannot type free text.
            var lblRole = new Label { Text = "Role", Font = AppTheme.BoldBodyFont, ForeColor = AppTheme.TextMuted, Location = new Point(20, 70), AutoSize = true };
            cboRole = new ComboBox
            {
                Location = new Point(140, 66),
                Width = 260,
                Font = AppTheme.BodyFont,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboRole.Items.AddRange(new object[] { "Teacher", "Admin", "Student" });
            cboRole.SelectedIndex = 0; // default selection when adding a new record

            // The three fields below (Name, Telephone, Email) are common to
            // every Person, so they always stay visible regardless of role.
            var lblName = new Label { Text = "Name", Font = AppTheme.BoldBodyFont, ForeColor = AppTheme.TextMuted, Location = new Point(20, 105), AutoSize = true };
            txtName = new TextBox { Location = new Point(140, 101), Width = 260, Font = AppTheme.BodyFont, BorderStyle = BorderStyle.FixedSingle };

            var lblPhone = new Label { Text = "Telephone", Font = AppTheme.BoldBodyFont, ForeColor = AppTheme.TextMuted, Location = new Point(20, 135), AutoSize = true };
            txtTelephone = new TextBox { Location = new Point(140, 131), Width = 260, Font = AppTheme.BodyFont, BorderStyle = BorderStyle.FixedSingle };

            var lblEmail = new Label { Text = "Email", Font = AppTheme.BoldBodyFont, ForeColor = AppTheme.TextMuted, Location = new Point(20, 165), AutoSize = true };
            txtEmail = new TextBox { Location = new Point(140, 161), Width = 260, Font = AppTheme.BodyFont, BorderStyle = BorderStyle.FixedSingle };

            // A light "card" panel visually frames the role-specific fields,
            // separating them from the common fields above.
            pnlSpecificCard = new Panel
            {
                Location = new Point(20, 200),
                Size = new Size(380, 145),
                BackColor = AppTheme.Background,
                BorderStyle = BorderStyle.FixedSingle
            };
            var lblSpecific = new Label
            {
                Text = "ROLE-SPECIFIC DETAILS",
                Font = AppTheme.BoldBodyFont,
                ForeColor = AppTheme.Accent,
                Location = new Point(12, 10),
                AutoSize = true
            };
            pnlSpecificCard.Controls.Add(lblSpecific);

            // ---------------- Teacher panel ----------------
            // Shown only when the Role combo box is set to "Teacher".
            // Collects Salary and the two subject names the teacher teaches.
            pnlTeacher = new Panel { Location = new Point(12, 35), Size = new Size(356, 100), Visible = false, BackColor = AppTheme.Background };
            AddFieldRow(pnlTeacher, "Salary:", 0, out txtTeacherSalary);
            AddFieldRow(pnlTeacher, "Subject 1:", 30, out txtTeacherSubject1);
            AddFieldRow(pnlTeacher, "Subject 2:", 60, out txtTeacherSubject2);

            // ---------------- Admin panel ----------------
            // Shown only when the Role combo box is set to "Admin".
            // Collects Salary, Full-time/Part-time status and weekly hours.
            pnlAdmin = new Panel { Location = new Point(12, 35), Size = new Size(356, 100), Visible = false, BackColor = AppTheme.Background };
            AddFieldRow(pnlAdmin, "Salary:", 0, out txtAdminSalary);
            pnlAdmin.Controls.Add(new Label { Text = "Employment:", Font = AppTheme.BodyFont, Location = new Point(0, 33), AutoSize = true });
            cboAdminEmploymentType = new ComboBox
            {
                Location = new Point(105, 30),
                Width = 150,
                Font = AppTheme.BodyFont,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboAdminEmploymentType.Items.AddRange(new object[] { "Full-time", "Part-time" });
            cboAdminEmploymentType.SelectedIndex = 0;
            pnlAdmin.Controls.Add(cboAdminEmploymentType);
            AddFieldRow(pnlAdmin, "Working hrs/wk:", 60, out txtAdminWorkingHours);

            // ---------------- Student panel ----------------
            // Shown only when the Role combo box is set to "Student".
            // Collects the names of the three subjects the student studies.
            pnlStudent = new Panel { Location = new Point(12, 35), Size = new Size(356, 100), Visible = false, BackColor = AppTheme.Background };
            AddFieldRow(pnlStudent, "Subject 1:", 0, out txtStudentSubject1);
            AddFieldRow(pnlStudent, "Subject 2:", 30, out txtStudentSubject2);
            AddFieldRow(pnlStudent, "Subject 3:", 60, out txtStudentSubject3);

            pnlSpecificCard.Controls.Add(pnlTeacher);
            pnlSpecificCard.Controls.Add(pnlAdmin);
            pnlSpecificCard.Controls.Add(pnlStudent);

            // ---------------- Save / Cancel buttons ----------------
            // Styled through AppTheme.StyleActionButton so they use the same
            // flat, coloured look as the buttons on the main window toolbar.
            btnSave = new Button { Text = "Save", Location = new Point(220, 360), Size = new Size(88, 34) };
            AppTheme.StyleActionButton(btnSave, AppTheme.Success, AppTheme.SuccessDark);

            btnCancel = new Button { Text = "Cancel", Location = new Point(312, 360), Size = new Size(88, 34) };
            AppTheme.StyleActionButton(btnCancel, AppTheme.Neutral, AppTheme.NeutralDark);

            // Add every top-level control to the form.
            Controls.AddRange(new Control[]
            {
                lblRole, cboRole,
                lblName, txtName,
                lblPhone, txtTelephone,
                lblEmail, txtEmail,
                pnlSpecificCard,
                btnSave, btnCancel,
                pnlHeader
            });

            AcceptButton = btnSave;
            CancelButton = btnCancel;
        }

        /// <summary>
        /// Small helper that creates a "Label: TextBox" row inside a
        /// role-specific panel at a given vertical offset, saving a lot of
        /// repeated boilerplate for the nine text boxes used across the
        /// three role panels.
        /// </summary>
        private void AddFieldRow(Panel parent, string labelText, int topOffset, out TextBox textBox)
        {
            var label = new Label
            {
                Text = labelText,
                Font = AppTheme.BodyFont,
                Location = new Point(0, topOffset + 3),
                AutoSize = true
            };
            var box = new TextBox
            {
                Location = new Point(105, topOffset),
                Width = 150,
                Font = AppTheme.BodyFont,
                BorderStyle = BorderStyle.FixedSingle
            };
            parent.Controls.Add(label);
            parent.Controls.Add(box);
            textBox = box;
        }

        /// <summary>Hooks up the event handlers for this dialog's controls.</summary>
        private void WireUpEvents()
        {
            cboRole.SelectedIndexChanged += (s, e) => ShowPanelForRole((string)cboRole.SelectedItem);
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
        }

        /// <summary>
        /// Shows the panel that matches the selected role and hides the
        /// other two, so the user only ever sees the fields relevant to the
        /// role they picked.
        /// </summary>
        private void ShowPanelForRole(string role)
        {
            pnlTeacher.Visible = (role == "Teacher");
            pnlAdmin.Visible = (role == "Admin");
            pnlStudent.Visible = (role == "Student");
        }

        /// <summary>
        /// When editing, pre-fills every control with the current values of
        /// the Person object supplied to the constructor, and locks the
        /// Role combo box because changing the "type" of an existing record
        /// is not supported (a Teacher cannot silently become a Student).
        /// </summary>
        private void LoadExistingPersonIntoForm(Person person)
        {
            txtName.Text = person.Name;
            txtTelephone.Text = person.Telephone;
            txtEmail.Text = person.Email;

            cboRole.SelectedItem = person.Role;
            cboRole.Enabled = false; // role cannot be changed once created
            ShowPanelForRole(person.Role);

            Dictionary<string, string> specific = person.GetSpecificFieldValues();

            if (person is Teacher)
            {
                txtTeacherSalary.Text = specific["Salary"];
                txtTeacherSubject1.Text = specific["Subject1"];
                txtTeacherSubject2.Text = specific["Subject2"];
            }
            else if (person is Admin)
            {
                txtAdminSalary.Text = specific["Salary"];
                cboAdminEmploymentType.SelectedItem = specific["EmploymentType"];
                txtAdminWorkingHours.Text = specific["WorkingHours"];
            }
            else if (person is Student)
            {
                txtStudentSubject1.Text = specific["Subject1"];
                txtStudentSubject2.Text = specific["Subject2"];
                txtStudentSubject3.Text = specific["Subject3"];
            }
        }

        /// <summary>
        /// Validates the input and, on success, either builds a brand new
        /// Teacher/Admin/Student (Add mode) or updates the existing object's
        /// properties in place (Edit mode). Any validation problem is shown
        /// to the user via a MessageBox and the dialog stays open so they
        /// can fix the mistake.
        /// </summary>
        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string role = (string)cboRole.SelectedItem;

                if (_personBeingEdited == null)
                {
                    // ---------------- ADD MODE ----------------
                    // Build a new object of the correct concrete type based
                    // on the role the user picked. Constructing the right
                    // subclass here is what lets the rest of the program
                    // treat every record uniformly as a "Person" afterwards
                    // (polymorphism).
                    if (role == "Teacher")
                    {
                        ResultPerson = new Teacher(
                            txtName.Text, txtTelephone.Text, txtEmail.Text,
                            ParseDecimal(txtTeacherSalary.Text, "Salary"),
                            txtTeacherSubject1.Text, txtTeacherSubject2.Text);
                    }
                    else if (role == "Admin")
                    {
                        ResultPerson = new Admin(
                            txtName.Text, txtTelephone.Text, txtEmail.Text,
                            ParseDecimal(txtAdminSalary.Text, "Salary"),
                            (string)cboAdminEmploymentType.SelectedItem,
                            ParseDouble(txtAdminWorkingHours.Text, "Working hours"));
                    }
                    else // Student
                    {
                        ResultPerson = new Student(
                            txtName.Text, txtTelephone.Text, txtEmail.Text,
                            txtStudentSubject1.Text, txtStudentSubject2.Text, txtStudentSubject3.Text);
                    }
                }
                else
                {
                    // ---------------- EDIT MODE ----------------
                    // Update the common fields first (inherited from Person).
                    _personBeingEdited.Name = txtName.Text;
                    _personBeingEdited.Telephone = txtTelephone.Text;
                    _personBeingEdited.Email = txtEmail.Text;

                    // Then update whatever role-specific fields apply,
                    // using a type check because only the concrete class
                    // exposes those extra properties.
                    if (_personBeingEdited is Teacher teacher)
                    {
                        teacher.Salary = ParseDecimal(txtTeacherSalary.Text, "Salary");
                        teacher.Subject1 = txtTeacherSubject1.Text;
                        teacher.Subject2 = txtTeacherSubject2.Text;
                    }
                    else if (_personBeingEdited is Admin admin)
                    {
                        admin.Salary = ParseDecimal(txtAdminSalary.Text, "Salary");
                        admin.EmploymentType = (string)cboAdminEmploymentType.SelectedItem;
                        admin.WorkingHours = ParseDouble(txtAdminWorkingHours.Text, "Working hours");
                    }
                    else if (_personBeingEdited is Student student)
                    {
                        student.Subject1 = txtStudentSubject1.Text;
                        student.Subject2 = txtStudentSubject2.Text;
                        student.Subject3 = txtStudentSubject3.Text;
                    }

                    ResultPerson = _personBeingEdited;
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                // Any validation failure (empty name, invalid number, etc.)
                // ends up here and is shown to the user without closing the
                // dialog, so they can correct their input.
                MessageBox.Show(this, ex.Message, "Invalid data",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>Small helper: parses a decimal and gives a friendly error on failure.</summary>
        private static decimal ParseDecimal(string text, string fieldName)
        {
            decimal result;
            if (!decimal.TryParse(text, out result))
            {
                throw new ArgumentException(fieldName + " must be a valid number.");
            }
            return result;
        }

        /// <summary>Small helper: parses a double and gives a friendly error on failure.</summary>
        private static double ParseDouble(string text, string fieldName)
        {
            double result;
            if (!double.TryParse(text, out result))
            {
                throw new ArgumentException(fieldName + " must be a valid number.");
            }
            return result;
        }
    }

    /// <summary>
    /// The main application window. Hosts a coloured header banner, a
    /// themed menu bar, a quick-action toolbar and a styled DataGridView
    /// that lists the Person records currently held in memory. All the
    /// required functionality - Add, View All, View By Role, Edit and
    /// Delete - is wired to both the menu items and the toolbar buttons.
    /// </summary>
    public class MainForm : Form
    {
        // ------------------------------------------------------------------
        // DATA STRUCTURE: a single List<Person> holds every record in the
        // system, regardless of whether it is a Teacher, Admin or Student.
        // A List<T> is an appropriate choice here because it grows and
        // shrinks automatically, so the application can store an unknown,
        // unlimited number of records without the programmer having to
        // manage array resizing manually.
        // ------------------------------------------------------------------
        private readonly List<Person> _people = new List<Person>();

        // The list currently rendered in the grid (either everyone, or a
        // role-filtered subset). Kept in parallel with the grid rows so a
        // selected row can be mapped straight back to its Person object.
        private List<Person> _currentView = new List<Person>();

        private MenuStrip menuStrip;
        private Panel headerPanel;
        private Panel toolbarPanel;
        private DataGridView gridPeople;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStatus;

        public MainForm()
        {
            BuildLayout();
            SeedSampleData(); // a few starter records so the grid isn't empty
            RefreshGrid(_people);
        }

        /// <summary>
        /// Builds the entire main window - menu bar, header banner, toolbar,
        /// grid and status bar - purely through code (no Designer.cs,
        /// nothing from the Toolbox). Every colour/font comes from
        /// AppTheme, which is what gives the finished window a consistent,
        /// professional appearance instead of the plain default WinForms
        /// look.
        /// </summary>
        private void BuildLayout()
        {
            Text = "Education Centre - Desktop Information System";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(980, 600);
            MinimumSize = new Size(760, 440);
            BackColor = AppTheme.Background;
            Font = AppTheme.BodyFont;

            // ---------------- Menu bar ----------------
            // This satisfies the "menu bar which provides access to each of
            // the aforementioned functionalities" requirement from the
            // brief. A custom renderer (ThemedMenuColors) makes it match
            // the navy theme instead of the default grey Windows menu.
            menuStrip = new MenuStrip
            {
                BackColor = AppTheme.Primary,
                Renderer = new ToolStripProfessionalRenderer(new ThemedMenuColors())
            };

            var recordsMenu = new ToolStripMenuItem("Records") { ForeColor = Color.White, Font = AppTheme.BoldBodyFont };

            // Each menu item is wired to a small handler method below via a
            // lambda expression - clicking the item calls the method.
            var addItem = new ToolStripMenuItem("+  Add New...");
            addItem.Click += (s, e) => AddNewRecord();

            var editItem = new ToolStripMenuItem("\u270E  Edit Selected...");
            editItem.Click += (s, e) => EditSelectedRecord();

            var deleteItem = new ToolStripMenuItem("\u2715  Delete Selected");
            deleteItem.Click += (s, e) => DeleteSelectedRecord();

            var exitItem = new ToolStripMenuItem("Exit");
            exitItem.Click += (s, e) => Close();

            recordsMenu.DropDownItems.Add(addItem);
            recordsMenu.DropDownItems.Add(editItem);
            recordsMenu.DropDownItems.Add(deleteItem);
            recordsMenu.DropDownItems.Add(new ToolStripSeparator());
            recordsMenu.DropDownItems.Add(exitItem);

            // "View" top-level menu: View All / View By Role (sub-menu)
            var viewMenu = new ToolStripMenuItem("View") { ForeColor = Color.White, Font = AppTheme.BoldBodyFont };

            var viewAllItem = new ToolStripMenuItem("\u27F3  View All");
            viewAllItem.Click += (s, e) => RefreshGrid(_people);

            var viewByRoleItem = new ToolStripMenuItem("View By Role");
            var viewTeachersItem = new ToolStripMenuItem("Teaching Staff");
            viewTeachersItem.Click += (s, e) => RefreshGrid(_people.Where(p => p.Role == "Teacher").ToList());
            var viewAdminItem = new ToolStripMenuItem("Administration");
            viewAdminItem.Click += (s, e) => RefreshGrid(_people.Where(p => p.Role == "Admin").ToList());
            var viewStudentsItem = new ToolStripMenuItem("Students");
            viewStudentsItem.Click += (s, e) => RefreshGrid(_people.Where(p => p.Role == "Student").ToList());

            viewByRoleItem.DropDownItems.Add(viewTeachersItem);
            viewByRoleItem.DropDownItems.Add(viewAdminItem);
            viewByRoleItem.DropDownItems.Add(viewStudentsItem);

            viewMenu.DropDownItems.Add(viewAllItem);
            viewMenu.DropDownItems.Add(viewByRoleItem);

            menuStrip.Items.Add(recordsMenu);
            menuStrip.Items.Add(viewMenu);

            MainMenuStrip = menuStrip;

            // ---------------- Coloured header banner ----------------
            // Purely visual - gives the window an identity/branding feel,
            // like a real product rather than a bare utility form.
            headerPanel = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = AppTheme.Primary };
            var lblTitle = new Label
            {
                Text = "Education Centre",
                Font = AppTheme.TitleFont,
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 8)
            };
            var lblSubtitle = new Label
            {
                Text = "Desktop Information System - Staff & Student Records",
                Font = AppTheme.SubTitleFont,
                ForeColor = Color.FromArgb(189, 199, 212),
                AutoSize = true,
                Location = new Point(22, 36)
            };
            headerPanel.Controls.Add(lblTitle);
            headerPanel.Controls.Add(lblSubtitle);

            // ---------------- Quick-action toolbar ----------------
            // A convenient, visually prominent shortcut to the exact same
            // functionality already offered by the "Records"/"View" menus.
            // Having both a menu bar and a toolbar is a common pattern in
            // professional desktop applications.
            toolbarPanel = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.White };

            var btnAdd = new Button { Text = "+  Add New", Size = new Size(120, 34), Location = new Point(16, 9) };
            AppTheme.StyleActionButton(btnAdd, AppTheme.Success, AppTheme.SuccessDark);
            btnAdd.Click += (s, e) => AddNewRecord();

            var btnEdit = new Button { Text = "\u270E  Edit", Size = new Size(100, 34), Location = new Point(144, 9) };
            AppTheme.StyleActionButton(btnEdit, AppTheme.Accent, Color.FromArgb(31, 97, 141));
            btnEdit.Click += (s, e) => EditSelectedRecord();

            var btnDelete = new Button { Text = "\u2715  Delete", Size = new Size(100, 34), Location = new Point(252, 9) };
            AppTheme.StyleActionButton(btnDelete, AppTheme.Danger, AppTheme.DangerDark);
            btnDelete.Click += (s, e) => DeleteSelectedRecord();

            var btnViewAll = new Button { Text = "\u27F3  View All", Size = new Size(110, 34), Location = new Point(360, 9) };
            AppTheme.StyleActionButton(btnViewAll, AppTheme.Neutral, AppTheme.NeutralDark);
            btnViewAll.Click += (s, e) => RefreshGrid(_people);

            toolbarPanel.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete, btnViewAll });

            // ---------------- Data grid ----------------
            gridPeople = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                GridColor = AppTheme.Border,
                EnableHeadersVisualStyles = false,
                Font = AppTheme.BodyFont,
                ColumnHeadersHeight = 38,
                RowTemplate = { Height = 32 }
            };
            // Styled column headers: dark navy background, white bold text -
            // matches the menu bar and header banner for a cohesive theme.
            gridPeople.ColumnHeadersDefaultCellStyle.BackColor = AppTheme.Primary;
            gridPeople.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gridPeople.ColumnHeadersDefaultCellStyle.Font = AppTheme.BoldBodyFont;
            gridPeople.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            gridPeople.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            // Selected row uses the accent blue; alternating rows are a
            // very light grey so long lists stay easy to scan.
            gridPeople.DefaultCellStyle.SelectionBackColor = AppTheme.Accent;
            gridPeople.DefaultCellStyle.SelectionForeColor = Color.White;
            gridPeople.DefaultCellStyle.Padding = new Padding(6, 2, 6, 2);
            gridPeople.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 251);
            gridPeople.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            gridPeople.Columns.Add("Name", "Name");
            gridPeople.Columns.Add("Telephone", "Telephone");
            gridPeople.Columns.Add("Email", "Email");
            gridPeople.Columns.Add("Role", "Role");
            gridPeople.Columns.Add("Details", "Role-specific details");
            // Double-clicking a row is a quick shortcut to editing it.
            gridPeople.CellDoubleClick += (s, e) => EditSelectedRecord();

            // ---------------- Status bar ----------------
            statusStrip = new StatusStrip { BackColor = AppTheme.PrimaryLight };
            lblStatus = new ToolStripStatusLabel("Ready") { ForeColor = Color.White, Font = AppTheme.BodyFont };
            statusStrip.Items.Add(lblStatus);

            // Order matters for docking in WinForms: controls are laid out
            // in the REVERSE of the order they are added when they share a
            // Dock edge, and a Dock=Fill control should be added first so
            // it correctly claims whatever space is left over. Adding them
            // in this order produces, top to bottom: menuStrip, header
            // banner, toolbar, [grid fills the middle], status bar at the
            // very bottom.
            Controls.Add(gridPeople);
            Controls.Add(statusStrip);
            Controls.Add(toolbarPanel);
            Controls.Add(headerPanel);
            Controls.Add(menuStrip);
        }

        /// <summary>
        /// Adds a handful of starter records purely so the application is
        /// not empty the first time it is run. Demonstrates that all three
        /// derived classes can be created and stored together in the same
        /// List&lt;Person&gt;.
        /// </summary>
        private void SeedSampleData()
        {
            _people.Add(new Teacher("Alice Johnson", "020-7000-1111", "alice.johnson@centre.ac.uk",
                                     38000m, "Mathematics", "Physics"));
            _people.Add(new Admin("Brian Lee", "020-7000-2222", "brian.lee@centre.ac.uk",
                                   26000m, "Full-time", 37.5));
            _people.Add(new Student("Chloe Smith", "020-7000-3333", "chloe.smith@centre.ac.uk",
                                     "English", "History", "Art"));
        }

        /// <summary>
        /// Redraws the grid from the supplied list of people (either the
        /// whole collection, or an already role-filtered subset). Uses
        /// polymorphism: it calls GetSpecificInfo() on each Person without
        /// caring whether the object underneath is a Teacher, Admin or
        /// Student - the correct override runs automatically.
        /// </summary>
        private void RefreshGrid(List<Person> peopleToShow)
        {
            _currentView = peopleToShow;
            gridPeople.Rows.Clear();

            foreach (Person person in _currentView)
            {
                gridPeople.Rows.Add(
                    person.Name,
                    person.Telephone,
                    person.Email,
                    person.Role,
                    person.GetSpecificInfo()); // <-- polymorphic call
            }

            lblStatus.Text = string.Format("   {0} record(s) shown   |   {1} total record(s)",
                                            _currentView.Count, _people.Count);
        }

        /// <summary>Opens the Add dialog and, if the user saves, stores the new record.</summary>
        private void AddNewRecord()
        {
            using (var form = new PersonEditForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK && form.ResultPerson != null)
                {
                    _people.Add(form.ResultPerson);
                    RefreshGrid(_people); // show the newly added record straight away
                }
            }
        }

        /// <summary>
        /// Opens the Edit dialog pre-filled with the currently selected
        /// grid row. Because PersonEditForm updates the object it was given
        /// directly, no extra work is needed here beyond refreshing the
        /// grid afterwards.
        /// </summary>
        private void EditSelectedRecord()
        {
            Person selected = GetSelectedPerson();
            if (selected == null)
            {
                MessageBox.Show(this, "Please select a record to edit.", "No selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var form = new PersonEditForm(selected))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    RefreshGrid(_currentView); // re-render with the updated values
                }
            }
        }

        /// <summary>Deletes the currently selected record, after asking for confirmation.</summary>
        private void DeleteSelectedRecord()
        {
            Person selected = GetSelectedPerson();
            if (selected == null)
            {
                MessageBox.Show(this, "Please select a record to delete.", "No selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult confirm = MessageBox.Show(this,
                string.Format("Delete the record for \"{0}\"?", selected.Name),
                "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                _people.Remove(selected);
                _currentView.Remove(selected);
                RefreshGrid(_currentView);
            }
        }

        /// <summary>
        /// Maps the selected grid row back to the matching Person object in
        /// _currentView (the two stay in the same order, so the row index
        /// is a direct index into the list).
        /// </summary>
        private Person GetSelectedPerson()
        {
            if (gridPeople.CurrentRow == null)
            {
                return null;
            }

            int index = gridPeople.CurrentRow.Index;
            if (index < 0 || index >= _currentView.Count)
            {
                return null;
            }

            return _currentView[index];
        }
    }

    // section 4

    /// <summary>
    /// Standard WinForms entry point. Kept minimal on purpose - all of the
    /// real work happens inside MainForm.
    /// </summary>
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}