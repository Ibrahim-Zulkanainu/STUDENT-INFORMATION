Imports System.IO
Public Class txtTelephone
    Private Sub frmStudent_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        cboTitle.Items.AddRange(New String() {"Mr.", "Mrs.", "Miss", "Dr.", "Prof."})

        cboGender.Items.AddRange(New String() {"Male", "Female"})

        cboOccupation.Items.AddRange(New String() {
        "Student", "Teacher", "Doctor", "Engineer", "Business Owner", "Other"
    })

        cboMaritalStatus.Items.AddRange(New String() {
        "Single", "Married", "Divorced", "Widowed"
    })

        cboReligion.Items.AddRange(New String() {
        "Christianity", "Islam", "Traditional", "Other"
    })

        cboRegion.Items.AddRange(New String() {
        "Ahafo", "Ashanti", "Bono", "Bono East",
        "Central", "Eastern", "Greater Accra",
        "North East", "Northern", "Oti",
        "Savannah", "Upper East", "Upper West",
        "Volta", "Western", "Western North"
    })

        txtAge.ReadOnly = True

        dtpDOB.MaxDate = Date.Today

        dgvStudents.Columns.Add("Title", "Title")
        dgvStudents.Columns.Add("Firstname", "Firstname")
        dgvStudents.Columns.Add("Surname", "Surname")
        dgvStudents.Columns.Add("Gender", "Gender")
        dgvStudents.Columns.Add("DOB", "Date of Birth")
        dgvStudents.Columns.Add("Age", "Age")
        dgvStudents.Columns.Add("Occupation", "Occupation")
        dgvStudents.Columns.Add("Telephone", "Telephone")
        dgvStudents.Columns.Add("Email", "Email")
        dgvStudents.Columns.Add("MaritalStatus", "Marital Status")
        dgvStudents.Columns.Add("Religion", "Religion")
        dgvStudents.Columns.Add("Region", "Region")

    End Sub

    Private Sub dtpDOB_ValueChanged(sender As Object, e As EventArgs) Handles dtpDOB.ValueChanged

        Dim age As Integer = Date.Today.Year - dtpDOB.Value.Year

        If dtpDOB.Value.Date > Date.Today.AddYears(-age) Then
            age -= 1
        End If

        txtAge.Text = age.ToString()

    End Sub
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click

        If txtFirstname.Text = "" Or txtSurname.Text = "" Or
           cboGender.Text = "" Or txtPhone.Text = "" Then

            MessageBox.Show("Please complete the required fields.",
                            "Missing Information",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)

            Exit Sub

        End If

        dgvStudents.Rows.Add(
            cboTitle.Text,
            txtFirstname.Text,
            txtSurname.Text,
            cboGender.Text,
            dtpDOB.Value.ToShortDateString(),
            txtAge.Text,
            cboOccupation.Text,
            txtPhone.Text,
            txtEmail.Text,
            cboMaritalStatus.Text,
            cboReligion.Text,
            cboRegion.Text
        )

        MessageBox.Show("Student information added successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information)

    End Sub
    Private Sub btnLoadPhoto_Click(sender As Object, e As EventArgs) Handles btnLoadPhoto.Click

        Dim openFile As New OpenFileDialog

        openFile.Title = "Select Student Photograph"
        openFile.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp"

        If openFile.ShowDialog() = DialogResult.OK Then

            Using stream As New FileStream(openFile.FileName, FileMode.Open, FileAccess.Read)

                Using tempImage As Image = Image.FromStream(stream)

                    If picStudent.Image IsNot Nothing Then
                        picStudent.Image.Dispose()
                    End If

                    picStudent.Image = New Bitmap(tempImage)

                End Using

            End Using

        End If

    End Sub
    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click

        Me.Close()

    End Sub

End Class
