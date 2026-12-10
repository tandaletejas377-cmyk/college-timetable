using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace tejas
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        public class Timetable
        {
            public string Day { get; set; }
            public string Department { get; set; }
            public string ClassName { get; set; }
            public string Batch { get; set; }
            public string Subject { get; set; }
            public string Teacher { get; set; }
            public string Room { get; set; }
            public string Type { get; set; }
            public string StartTime { get; set; }
            public string EndTime { get; set; }
        }

        static List<Timetable> timetableData = new List<Timetable>();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (timetableData.Count == 0)
            {
                LoadData();
            }

            if (!IsPostBack)
            {
                string today = DateTime.Now.DayOfWeek.ToString();

                if (ddlDay.Items.FindByValue(today) != null)
                {
                    ddlDay.SelectedValue = today;
                }
                lblDay.Text = today;
            }
            string[] days =
                {
                "Monday",
                "Tuesday",
                "Wednesday",
                "Thursday",
                "Friday",
                "Saturday"
            };
        }

        protected void ddlDepartment_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlClass.Items.Clear();

            if (ddlDepartment.SelectedValue == "Computer" ||
                ddlDepartment.SelectedValue == "AIML")
            {
                ddlClass.Items.Add(new ListItem("FY-A", "FY-A"));
                ddlClass.Items.Add(new ListItem("FY-B", "FY-B"));

                ddlClass.Items.Add(new ListItem("SY-A", "SY-A"));
                ddlClass.Items.Add(new ListItem("SY-B", "SY-B"));

                ddlClass.Items.Add(new ListItem("TY-A", "TY-A"));
                ddlClass.Items.Add(new ListItem("TY-B", "TY-B"));
            }
            else if (ddlDepartment.SelectedValue == "Civil" ||
                     ddlDepartment.SelectedValue == "Mechanical" ||
                     ddlDepartment.SelectedValue == "Electrical")
            //ddlDepartment.SelectedValue == "Electronics")
            {
                ddlClass.Items.Add(new ListItem("FY", "FY"));
                ddlClass.Items.Add(new ListItem("SY", "SY"));
                ddlClass.Items.Add(new ListItem("TY", "TY"));
            }
        }
        private void LoadData()
        {
            // MONDAY COMPUTER FY-CO-A
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Computer",
                ClassName = "FY-A",
                Batch = "All",
                Subject = "YOGA AND MEDITATION",
                Teacher = "Prof. S.S.Pawar",
                Room = "305",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Computer",
                ClassName = "FY-A",
                Batch = "All",
                Subject = "COMMUNICATION SKILL (ENGLISH)",
                Teacher = "Prof.V.N.BORDE",
                Room = "305",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Computer",
                ClassName = "FY-A",
                Batch = "A1",
                Subject = "ENGEENIRING GRAPHICS",
                Teacher = "Prof. A.R.Umarkar",
                Room = "EX-15",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Computer",
                ClassName = "FY-A",
                Batch = "A2",
                Subject = "ENGINEERING WORKSHOP PRACTICE",
                Teacher = "Prof.M.S.Ansari",
                Room = "337",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Computer",
                ClassName = "FY-A",
                Batch = "A1",
                Subject = "ENGEENIRING GRAPHICS",
                Teacher = "Prof. A.R.Umarkar",
                Room = "EX-15",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Computer",
                ClassName = "FY-A",
                Batch = "A2",
                Subject = "BASIC SCINCE",
                Teacher = "Prof.R.A.Vaidya",
                Room = "315",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            // TUESDAY  COMPUTER
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Computer",
                ClassName = "FY-A",
                Batch = "All",
                Subject = "BASIC MATHMATIC",
                Teacher = "Prof.R.B.MANOHARE",
                Room = "305",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Computer",
                ClassName = "FY-A",
                Batch = "All",
                Subject = "ENGENIRING GRAPHIC",
                Teacher = "Prof.A.R.UMARKAR",
                Room = "305",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Computer",
                ClassName = "FY-A",
                Batch = "All",
                Subject = "BASIC SCINCE",
                Teacher = "Prof.R.A.VAIDYA",
                Room = "305",
                Type = "Lecture",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Computer",
                ClassName = "FY-A",
                Batch = "All",
                Subject = "COMMUNICATION SKILL (ENGLISH)",
                Teacher = "Prof. V.N.BORDE",
                Room = "305",
                Type = "Lecture",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Computer",
                ClassName = "FY-A",
                Batch = "A1",
                Subject = "FANDAMENTALS OF ICT",
                Teacher = "Prof.S.S.Pawar",
                Room = "323-B",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Computer",
                ClassName = "FY-A",
                Batch = "A2",
                Subject = "ENGINEERING WORKSHOP PRACTICE",
                Teacher = "Prof M.S.Ansari",
                Room = "337",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            //WEDNESDAY COMPUTER
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Computer",
                ClassName = "FY-A",
                Batch = "All",
                Subject = "FUNDAMENTALS OF ICT",
                Teacher = "Prof.S.S.Pawar",
                Room = "305",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Computer",
                ClassName = "FY-A",
                Batch = "All",
                Subject = "BASIC SCIENCE",
                Teacher = "Prof.S.U.Nagrale",
                Room = "305",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Computer",
                ClassName = "FY-A",
                Batch = "A1",
                Subject = "BASIC SCINCE",
                Teacher = "Prof.S.U.Nagrale",
                Room = "305",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Computer",
                ClassName = "FY-A",
                Batch = "A2",
                Subject = "BASIC SCINCE",
                Teacher = "Prof.S.U.Nagrale",
                Room = "305",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Computer",
                ClassName = "FY-A",
                Batch = "A1",
                Subject = "COMMUNICATION SKILLS(ENGLISH)",
                Teacher = "Prof.V.N.Bhorde",
                Room = "339",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Computer",
                ClassName = "FY-A",
                Batch = "A2",
                Subject = "BASIC MATHEMATICS",
                Teacher = "Prof.S.S.Pawar",
                Room = "323-B",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            // Thursday
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Computer",
                ClassName = "FY-A",
                Batch = "All",
                Subject = "BASIC MATHMATIC",
                Teacher = "Prof. R.B.MANOHARE",
                Room = "305",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Computer",
                ClassName = "FY-A",
                Batch = "All",
                Subject = "COMMUNICATION SKILLS(ENGLISH)",
                Teacher = "Prof.V.N.Bhorde",
                Room = "305",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Computer",
                ClassName = "FY-A",
                Batch = "All",
                Subject = "ENGINEERING GRAPHICS",
                Teacher = "Prof.A.R.Umarkar",
                Room = "305",
                Type = "Lecture",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Computer",
                ClassName = "FY-A",
                Batch = "All",
                Subject = "BASIC SCIENCE",
                Teacher = "Prof. R.V.VAIDYA",
                Room = "305",
                Type = "Lecture",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Computer",
                ClassName = "FY-A",
                Batch = "A2",
                Subject = "FUNDAMENTALS OF ICT",
                Teacher = "Prof.S.S.Pawar",
                Room = "305",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            //friday
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Computer",
                ClassName = "FY-A",
                Batch = "All",
                Subject = "BASIC SCIENCE",
                Teacher = "Prof.R.A.Vaidya",
                Room = "305",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Computer",
                ClassName = "FY-A",
                Batch = "All",
                Subject = "BASIC MATHEMATICS",
                Teacher = "Prof.R.B.Manohare",
                Room = "305",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Computer",
                ClassName = "FY-A",
                Batch = "A1",
                Subject = "ENGINEERING WORKSHOP PRACTICE",
                Teacher = "Prof M.S.Ansari",
                Room = "337",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Computer",
                ClassName = "FY-A",
                Batch = "A2",
                Subject = "COMMUNICATION SKILLS(ENGLISH)",
                Teacher = "Prof.V.N.Bhorde",
                Room = "338",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Computer",
                ClassName = "FY-A",
                Batch = "A1",
                Subject = "BASIC MATHEMATICS",
                Teacher = "Prof.R.B.Manohare",
                Room = "305",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Computer",
                ClassName = "FY-A",
                Batch = "A2",
                Subject = "ENGINEERING GRAPHICS",
                Teacher = "Prof.A.R.Umarkar",
                Room = "337",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            // SATURDAY COMPUTER FY-CO-A
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Computer",
                ClassName = "FY-A",
                Batch = "A1",
                Subject = "ENGINEERING WORKSHOP",
                Teacher = "Prof M.S.Ansari",
                Room = "305",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Computer",
                ClassName = "FY-A",
                Batch = "A2",
                Subject = "ENGINEERING GRAPHICS",
                Teacher = "Prof.A.R.Umarkar",
                Room = "337",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Computer",
                ClassName = "FY-A",
                Batch = "All",
                Subject = "BASIC MATHEMATICS",
                Teacher = "Prof.R.B.Manohare",
                Room = "305",
                Type = "Lecture",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Computer",
                ClassName = "FY-A",
                Batch = "All",
                Subject = "LIBRARY",
                Teacher = "--",
                Room = "---",
                Type = "--",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Computer",
                ClassName = "FY-A",
                Batch = "A1",
                Subject = "TG",
                Teacher = "Prof.S.S.Pawar",
                Room = "--",
                Type = "--",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Computer",
                ClassName = "FY-A",
                Batch = "A2",
                Subject = "TG",
                Teacher = "Prof.V.N.Bhorde",
                Room = "--",
                Type = "--",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            //FY-CO-B OMPUTER 
            //MONDAY COMPUTER
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Computer",
                ClassName = "FY-B",
                Batch = "All",
                Subject = "BASIC MATHMATIC",
                Teacher = "Prof.R.B.MANOHARE",
                Room = "325",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Computer",
                ClassName = "FY-B",
                Batch = "All",
                Subject = "FUNDAMENTALS OF ICT",
                Teacher = "Prof.S.S.PAWAR",
                Room = "325",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Computer",
                ClassName = "FY-B",
                Batch = "B1",
                Subject = "BASIC SCINCE-PH",
                Teacher = "Prof.S.U.NAGRALE",
                Room = "304",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Computer",
                ClassName = "FY-B",
                Batch = "B2",
                Subject = "BASIC SCINCE-CH",
                Teacher = "Prof. R.A.VAIDYA",
                Room = "316",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Computer",
                ClassName = "FY-B",
                Batch = "B1",
                Subject = "TEACHER GARDIEN",
                Teacher = "Prof.S.U.NAGRALE",
                Room = "--",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Computer",
                ClassName = "FY-B",
                Batch = "B2",
                Subject = "TEACHER GARDIEN",
                Teacher = "Prof.R.B.MANOHARE",
                Room = "--",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            //TUESDAY COMPUTER
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Computer",
                ClassName = "FY-B",
                Batch = "B1",
                Subject = "ENGINEERING WORKSHOP PRACTICE",
                Teacher = "Prof.A.M.GAJBHAYE",
                Room = "337",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Computer",
                ClassName = "FY-B",
                Batch = "B2",
                Subject = "ENGINEERING GRAPHICS",
                Teacher = "Prof.H.R.GHAN",
                Room = "--",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Computer",
                ClassName = "FY-B",
                Batch = "All",
                Subject = "COMMUNICATION SKILLS (ENGLISH)",
                Teacher = "Prof.V.N.BHORDE",
                Room = "325",
                Type = "LECTURE",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Computer",
                ClassName = "FY-B",
                Batch = "All",
                Subject = "BASIC SCINCE-CH",
                Teacher = "Prof. R.A.VAIDYA",
                Room = "325",
                Type = "LECTURE",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Computer",
                ClassName = "FY-B",
                Batch = "All",
                Subject = "ENGINEERING GRAPHICS",
                Teacher = "Prof.H.R.GHAN",
                Room = "305",
                Type = "LECTURE",
                StartTime = "13:15",
                EndTime = "14:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Computer",
                ClassName = "FY-B",
                Batch = "All",
                Subject = "BASIC MATHEMATICS",
                Teacher = "Prof.R.B.MANOHARE",
                Room = "305",
                Type = "LECTURE",
                StartTime = "14:15",
                EndTime = "15:15"
            });
            //WEDNESDAY COMPUTER
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Computer",
                ClassName = "FY-B",
                Batch = "B1",
                Subject = "ENGINEERING WORKSHOP PRACTICE",
                Teacher = "Prof.A.M.GAJBHARE",
                Room = "337",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Computer",
                ClassName = "FY-B",
                Batch = "B2",
                Subject = "BASIC MATHEMATICS",
                Teacher = "Prof.R.B.MANOHARE",
                Room = "325",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Computer",
                ClassName = "FY-B",
                Batch = "B1",
                Subject = "FUNDAMENTALS OF ICT",
                Teacher = "Prof.S.S.PAWAR",
                Room = "339",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Computer",
                ClassName = "FY-B",
                Batch = "B2",
                Subject = "ENGINEERING WORKSHOP PRACTICE",
                Teacher = "Prof. A.M.GAJBHAYE",
                Room = "337",
                Type = "Practical",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Computer",
                ClassName = "FY-B",
                Batch = "B1",
                Subject = "BASIC SCIENCE-CH",
                Teacher = "Prof.R.A.VAIDYA",
                Room = "304",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Computer",
                ClassName = "FY-B",
                Batch = "All",
                Subject = "BASIC SCIENCE-PH",
                Teacher = "Prof.S.U.NAGRALE",
                Room = "316",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            //THURSDAY COMPUTER
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Computer",
                ClassName = "FY-B",
                Batch = "B1",
                Subject = "ENGINEERING GRAPHICS",
                Teacher = "Prof.H.R.GHAN",
                Room = "--",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Computer",
                ClassName = "FY-B",
                Batch = "B2",
                Subject = "FUNDAMENTALS OF ICT",
                Teacher = "Prof.S.S.PAWAR",
                Room = "339",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Computer",
                ClassName = "FY-B",
                Batch = "All",
                Subject = "BASIC SCIENCE-PH",
                Teacher = "Prof.S.U.NAGRALE",
                Room = "325",
                Type = "LECTURE",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Computer",
                ClassName = "FY-B",
                Batch = "All",
                Subject = "COMMUNICATION SKILLS (ENGLISH)",
                Teacher = "Prof.V.N.BHORDE",
                Room = "325",
                Type = "LECTURE",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Computer",
                ClassName = "FY-B",
                Batch = "B1",
                Subject = "BASIC MATHEMATICS",
                Teacher = "Prof.R.B.MANOHARE",
                Room = "325",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Computer",
                ClassName = "FY-B",
                Batch = "B2",
                Subject = "ENGINEERING WORKSHOP PRACTICE",
                Teacher = "Prof.A.M.GAJBHAYE",
                Room = "337",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            //FRIDAY COMPUTER
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Computer",
                ClassName = "FY-B",
                Batch = "All",
                Subject = "YOGA AND MEDITATION",
                Teacher = "Prof.S.S.PAWAR",
                Room = "325",
                Type = "LECTURE",
                StartTime = "08:00",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Computer",
                ClassName = "FY-B",
                Batch = "All",
                Subject = "COMMUNICATION SKILLS (ENGLISH)",
                Teacher = "Prof. V.N.BHORDE",
                Room = "325",
                Type = "LECTURE",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Computer",
                ClassName = "FY-B",
                Batch = "All",
                Subject = "ENGINEERING GRAPHICS",
                Teacher = "Prof.H.R.GHAN",
                Room = "325",
                Type = "LECTURE",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Computer",
                ClassName = "FY-B",
                Batch = "All",
                Subject = "BASIC MATHEMATICS",
                Teacher = "Prof.R.B.MANOHARE",
                Room = "325",
                Type = "LECTURE",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Computer",
                ClassName = "FY-B",
                Batch = "B1",
                Subject = "ENGINEERING GRAPHICS",
                Teacher = "Prof.H.R.GHAN",
                Room = "--",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Computer",
                ClassName = "FY-B",
                Batch = "B2",
                Subject = "COMMUNICATION SKILLS(ENGLISH)",
                Teacher = "Prof.V.N.BHORDE",
                Room = "338",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            //SATURDAY COMPUTER
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Computer",
                ClassName = "FY-B",
                Batch = "B1",
                Subject = "COMMUNICATION SKILLS (ENGLISH)",
                Teacher = "Prof.V.N.BHORDE",
                Room = "338",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Computer",
                ClassName = "FY-B",
                Batch = "B2",
                Subject = "ENGINEERING GRAPHICS",
                Teacher = "Prof.H.R.GHAN",
                Room = "--",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Computer",
                ClassName = "FY-B",
                Batch = "All",
                Subject = "BASIC SCIENCE-PH",
                Teacher = "Prof.S.U.NAGRALE",
                Room = "325",
                Type = "LECTURE",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Computer",
                ClassName = "FY-B",
                Batch = "All",
                Subject = "BASIC MATHEMATICS",
                Teacher = "Prof.R.B.MANOHARE",
                Room = "325",
                Type = "LECTURE",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Computer",
                ClassName = "FY-B",
                Batch = "All",
                Subject = "BASIC SCIENCE-CH",
                Teacher = "Prof.R.A.VAIDYA",
                Room = "325",
                Type = "LECTURE",
                StartTime = "13:15",
                EndTime = "14:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Computer",
                ClassName = "FY-B",
                Batch = "All",
                Subject = "LIBARY",
                Teacher = "--",
                Room = "--",
                Type = "LECTURE",
                StartTime = "14:15",
                EndTime = "15:15"
            });
            //SY-CO-A computer
            // MONDAY COMPUTER SY-CO-A
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "A1",
                Subject = "Digital Techniques",
                Teacher = "Prof.A.R.Bhatkar",
                Room = "330-B",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "A2",
                Subject = "Data Structure using C",
                Teacher = "Prof.M.N.Pandav",
                Room = "323-A",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "A3",
                Subject = "Object Oriented Programming using C++",
                Teacher = "Prof.A.G.Jadhav",
                Room = "322",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "All",
                Subject = "Digital Techniques",
                Teacher = "Prof.A.R.Bhatkar",
                Room = "314",
                Type = "Lecture",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "All",
                Subject = "Data Structure using C",
                Teacher = "Prof.M.N.Pandav",
                Room = "314",
                Type = "Lecture",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "A1",
                Subject = "TG",
                Teacher = "Prof.A.Z.Siddiqui",
                Room = "--",
                Type = "--",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "A2",
                Subject = "TG",
                Teacher = "Prof.A.R.Bhatkar",
                Room = "--",
                Type = "--",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "A3",
                Subject = "Digital Techniques",
                Teacher = "Prof.A.R.Bhatkar",
                Room = "330-B",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            // TUESDAY COMPUTER SY-CO-A
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "A1",
                Subject = "Object Oriented Programming using C++",
                Teacher = "Prof.A.G.Jadhav",
                Room = "322",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "A2",
                Subject = "Data Structure using C",
                Teacher = "Prof.M.N.Pandav",
                Room = "323-A",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "A3",
                Subject = "Computer Graphics",
                Teacher = "Prof.A.G.Jadhav",
                Room = "323-B",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "All",
                Subject = "Database Management System",
                Teacher = "Prof.A.Z.Siddiqui",
                Room = "314",
                Type = "Lecture",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "All",
                Subject = "Data Structure using C",
                Teacher = "Prof.M.N.Pandav",
                Room = "314",
                Type = "Lecture",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "All",
                Subject = "Database Management System",
                Teacher = "Prof.A.Z.Siddiqui",
                Room = "314",
                Type = "Lecture",
                StartTime = "13:15",
                EndTime = "14:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "All",
                Subject = "Digital Techniques",
                Teacher = "Prof.A.R.Bhatkar",
                Room = "314",
                Type = "Lecture",
                StartTime = "14:15",
                EndTime = "15:15"
            });
            // WEDNESDAY COMPUTER SY-CO-A
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "All",
                Subject = "Object Oriented Programming using C++",
                Teacher = "Prof.A.G.Jadhav",
                Room = "314",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "All",
                Subject = "Database Management System",
                Teacher = "Prof.A.Z.Siddiqui",
                Room = "314",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "A1",
                Subject = "Computer Graphics",
                Teacher = "Prof.M.S.Ansari",
                Room = "322",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "A2",
                Subject = "Database Management System",
                Teacher = "Prof.A.Z.Siddiqui",
                Room = "323-B",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "A3",
                Subject = "Data Structure using C",
                Teacher = "Prof.M.N.Pandav",
                Room = "323-A",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "A1",
                Subject = "Object Oriented Programming using C++",
                Teacher = "Prof.A.G.Jadhav",
                Room = "322",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "A2",
                Subject = "Database Management System",
                Teacher = "Prof.A.Z.Siddiqui",
                Room = "323-B",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "A3",
                Subject = "TG",
                Teacher = "Prof.V.D.Gulve",
                Room = "--",
                Type = "--",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            // THURSDAY COMPUTER SY-CO-A
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "All",
                Subject = "Computer Graphics",
                Teacher = "Prof.M.S.Ansari",
                Room = "314",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "All",
                Subject = "Data Structure using C",
                Teacher = "Prof.M.N.Pandav",
                Room = "314",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "A1",
                Subject = "Database Management System",
                Teacher = "Prof.A.Z.Siddiqui",
                Room = "323-B",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "A2",
                Subject = "Computer Graphics",
                Teacher = "Prof.M.S.Ansari",
                Room = "322",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "A3",
                Subject = "Data Structure using C",
                Teacher = "Prof.M.N.Pandav",
                Room = "323-A",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "All",
                Subject = "Database Management System",
                Teacher = "Prof.A.Z.Siddiqui",
                Room = "314",
                Type = "Lecture",
                StartTime = "13:15",
                EndTime = "14:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "All",
                Subject = "Essence Of Indian Constitution",
                Teacher = "Prof.S.R.Dipke",
                Room = "314",
                Type = "Lecture",
                StartTime = "14:15",
                EndTime = "15:15"
            });
            // FRIDAYS COMPUTER SY-CO-A
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "A1",
                Subject = "Data Structure using C",
                Teacher = "Prof.M.N.Pandav",
                Room = "323-A",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "A2",
                Subject = "Object Oriented Programming using C++",
                Teacher = "Prof.A.G.Jadhav",
                Room = "322",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "A1",
                Subject = "Digital Techniques",
                Teacher = "Prof.A.R.Bhatkar",
                Room = "330-B",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "All",
                Subject = "Object Oriented Programming using C++",
                Teacher = "Prof.A.G.Jadhav",
                Room = "314",
                Type = "Lecture",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "All",
                Subject = "Data Structure using C",
                Teacher = "Prof.M.N.Pandav",
                Room = "314",
                Type = "Lecture",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "All",
                Subject = "Object Oriented Programming using C++ ",
                Teacher = "Prof.A.G.Jadhav",
                Room = "314",
                Type = "Lecture (Tutorial)",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            // SATURDAY COMPUTER SY-CO-A
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "All",
                Subject = "Digital Techniques",
                Teacher = "Prof.A.R.Bhatkar",
                Room = "314",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "All",
                Subject = "Object Oriented Programming using C++",
                Teacher = "Prof.A.G.Jadhav",
                Room = "314",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "A1",
                Subject = "Data Structure using C",
                Teacher = "Prof.M.N.Pandav",
                Room = "323-A",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "A2",
                Subject = "Object Oriented Programming using C++",
                Teacher = "Prof.A.G.Jadhav",
                Room = "322",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "A3",
                Subject = "Database Management System",
                Teacher = "Prof.A.Z.Siddiqui",
                Room = "323-B",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "A1",
                Subject = "Database Management System",
                Teacher = "Prof.A.Z.Siddiqui",
                Room = "323-B",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "A2",
                Subject = "Digital Techniques",
                Teacher = "Prof.A.R.Bhatkar",
                Room = "330-B",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Computer",
                ClassName = "SY-A",
                Batch = "A3",
                Subject = "Object Oriented Programming using C++",
                Teacher = "Prof.A.G.Jadhav",
                Room = "322",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            //SY-CO-B computer
            // MONDAY COMPUTER SY-CO-B
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "All",
                Subject = "Data Structure using C",
                Teacher = "Prof.S.M.Shaikh",
                Room = "325",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15	"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "All",
                Subject = "Database Management System",
                Teacher = "Prof.A.M.Gajbhaye",
                Room = "325",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "All",
                Subject = "Object Oriented Programming using C++",
                Teacher = "Prof.V.D.Gulve",
                Room = "325",
                Type = "Lecture(tutorial)",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "B1",
                Subject = "Object Oriented Programming using C++",
                Teacher = "Prof.V.D.Gulve",
                Room = "322",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "B2",
                Subject = "Database Management System",
                Teacher = "Prof.A.M.Gajbhaye",
                Room = "323-B",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "B3",
                Subject = "Computer Graphics",
                Teacher = "Prof.M.G.Unhale",
                Room = "323-A",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            // TUESDAY COMPUTER SY-CO-B
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "All",
                Subject = "Digital Techniques",
                Teacher = "Prof.A.R.Bhatkar",
                Room = "325",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "All",
                Subject = "Computer Graphics",
                Teacher = "Prof.M.G.Unhale",
                Room = "325",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "B1",
                Subject = "Digital Techniques",
                Teacher = "Prof.A.R.Bhatkar",
                Room = "330-B",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "B2",
                Subject = "Data Structure using C",
                Teacher = "Prof.S.M.Shaikh",
                Room = "323-A",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "B3",
                Subject = "Database Management System	",
                Teacher = "Prof.A.M.Gajbhaye",
                Room = "323-B",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "14:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "All",
                Subject = "Database Management System	",
                Teacher = "Prof.A.M.Gajbhaye",
                Room = "325",
                Type = "Lecture",
                StartTime = "13:15",
                EndTime = "14:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "All",
                Subject = "Data Structure using C",
                Teacher = "Prof.S.M.Shaikh",
                Room = "314&325",
                Type = "Lecture",
                StartTime = "14:15",
                EndTime = "15:15"
            });
            // WEDNESDAY COMPUTER SY-CO-B
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "B1",
                Subject = "Data Structure using C",
                Teacher = "Prof.S.M.Shaikh",
                Room = "323-A",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "B2",
                Subject = "Object Oriented Programming using C++",
                Teacher = "Prof.V.D.Gulve",
                Room = "322",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "B3",
                Subject = "Digital Techniques",
                Teacher = "Prof.A.R.Bhatkar",
                Room = "330-B",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "All",
                Subject = "Object Oriented Programming using C++",
                Teacher = "Prof.V.D.Gulve",
                Room = "314",
                Type = "Lecture",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "All",
                Subject = "Essence Of Indian Constitution",
                Teacher = "Prof.S.R.Dipke",
                Room = "314",
                Type = "Lecture",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "All",
                Subject = "Database Management System (tutorial)",
                Teacher = "Prof.A.M.Gajbhaye",
                Room = "314",
                Type = "Lecture",
                StartTime = "13:15",
                EndTime = "14:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "All",
                Subject = "Digital Techniques",
                Teacher = "Prof.A.R.Bhatkar",
                Room = "314",
                Type = "Lecture",
                StartTime = "14:15",
                EndTime = "15:15"
            });
            // THURSDAY COMPUTER SY-CO-B
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "B1",
                Subject = "Computer Graphics",
                Teacher = "Prof.M.G.Unhale",
                Room = "323-A",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "B2",
                Subject = "Database Management System",
                Teacher = "Prof.A.M.Gajbhaye",
                Room = "323-B",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "B3",
                Subject = "Data Structure using C",
                Teacher = "Prof.S.M.Shaikh",
                Room = "323-A",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "All",
                Subject = "Object Oriented Programming using C++",
                Teacher = "Prof.V.D.Gulve",
                Room = "314",
                Type = "Lecture",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "All",
                Subject = "Digital Techniques",
                Teacher = "Prof.A.R.Bhatkar",
                Room = "314",
                Type = "Lecture",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "B1",
                Subject = "TG",
                Teacher = "Prof.A.G.Jadhav",
                Room = "325",
                Type = "Lecture",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "B2",
                Subject = "Data Structure using C",
                Teacher = "Prof.S.M.Shaikh",
                Room = "323-A",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "B3",
                Subject = "Object Oriented Programming using C++",
                Teacher = "Prof.V.D.Gulve",
                Room = "322",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            // FRIDAY COMPUTER SY-CO-B
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "All",
                Subject = "Database Management System",
                Teacher = "Prof.A.M.Gajbhaye",
                Room = "314",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "All",
                Subject = "Data Structure using C",
                Teacher = "Prof.S.M.Shaikh",
                Room = "314",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "B2",
                Subject = "Database Management System",
                Teacher = "Prof.A.M.Gajbhaye",
                Room = "323-B",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "B2",
                Subject = "Digital Techniques",
                Teacher = "Prof.A.R.Bhatkar",
                Room = "330-B",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "B3",
                Subject = "Object Oriented Programming using C++",
                Teacher = "Prof.V.D.Gulve",
                Room = "322",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "B1",
                Subject = "Object Oriented Programming using C++",
                Teacher = "Prof.V.D.Gulve",
                Room = "322",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "B2",
                Subject = "Computer Graphics",
                Teacher = "Prof.M.G.Unhale",
                Room = "323-A",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "B3",
                Subject = "Database Management System",
                Teacher = "Prof.A.M.Gajbhaye",
                Room = "323-B",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            // SATURDAY COMPUTER SY-CO-B
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "B1",
                Subject = "Database Management System",
                Teacher = "Prof.A.M.Gajbhaye",
                Room = "323-B",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "B2",
                Subject = "Object Oriented Programming using C++",
                Teacher = "Prof.V.D.Gulve",
                Room = "322",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "B3",
                Subject = "Data Structure using C",
                Teacher = "Prof.S.M.Shaikh",
                Room = "323-A",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "All",
                Subject = "Object Oriented Programming using C++",
                Teacher = "Prof.V.D.Gulve",
                Room = "314",
                Type = "Lecture",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "B1",
                Subject = "Data Structure using C",
                Teacher = "Prof.S.M.Shaikh",
                Room = "314",
                Type = "Lecture",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "B1",
                Subject = "Data Structure using C",
                Teacher = "Prof.S.M.Shaikh",
                Room = "323-A",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "B2",
                Subject = "TG",
                Teacher = "Prof.A.M.Gajbhaye",
                Room = "--",
                Type = "--",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Computer",
                ClassName = "SY-B",
                Batch = "B3",
                Subject = "TG",
                Teacher = "Prof.M.G.Unhale",
                Room = "--",
                Type = "--",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            //TY-CO-A computer
            //MONDAY COMPUTER TY CO-A
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Computer",
                ClassName = "TY-A",
                Batch = "All",
                Subject = "Cloud Computing",
                Teacher = "Prof.M.M.KAPSE",
                Room = "324",
                Type = "LECTURE",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Computer",
                ClassName = "TY-A",
                Batch = "All",
                Subject = "Operating System",
                Teacher = "Prof.M.S.ANSARI",
                Room = "324",
                Type = "LECTURE",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Computer",
                ClassName = "TY-A",
                Batch = "All",
                Subject = "Entrepreneurship Development And Startups",
                Teacher = "Prof.S.M.SHAIKH",
                Room = "324",
                Type = "LECTURE",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Computer",
                ClassName = "TY-A",
                Batch = "All",
                Subject = "Software Engineering",
                Teacher = "Prof.S.R.DIPKE",
                Room = "324",
                Type = "LECTURE",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Computer",
                ClassName = "TY-A",
                Batch = "All",
                Subject = "Industrial training",
                Teacher = "--",
                Room = "324",
                Type = "--",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            //TUESDAY COMPUTER
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Computer",
                ClassName = "TY-A",
                Batch = "All",
                Subject = "Cloud Computing",
                Teacher = "Prof.M.M.KAPSE",
                Room = "324",
                Type = "LECTURE",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Computer",
                ClassName = "TY-A",
                Batch = "All",
                Subject = "Software Engineering",
                Teacher = "Prof.S.R.Dipke",
                Room = "324",
                Type = "LECTURE",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Computer",
                ClassName = "TY-A",
                Batch = "A1",
                Subject = "Software Engineering",
                Teacher = "Prof.S.R.Dipke",
                Room = "339",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Computer",
                ClassName = "TY-A",
                Batch = "A2",
                Subject = "Operating System",
                Teacher = "Prof.M.S.ANSARI",
                Room = "322",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Computer",
                ClassName = "TY-A",
                Batch = "All",
                Subject = "Industrial training",
                Teacher = "--",
                Room = "324",
                Type = "--",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            //WEDNESDAY COMPUTER
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Computer",
                ClassName = "TY-A",
                Batch = "A1",
                Subject = "Operating System",
                Teacher = "Prof.M.S.ANSARI",
                Room = "322B",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Computer",
                ClassName = "TY-A",
                Batch = "A2",
                Subject = "Cloud Computing",
                Teacher = "Prof.M.M.KAPSE",
                Room = "339",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Computer",
                ClassName = "TY-A",
                Batch = "ALL",
                Subject = "Industrial training",
                Teacher = "--",
                Room = "324",
                Type = "--",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Computer",
                ClassName = "TY-A",
                Batch = "A1",
                Subject = "Entrepreneurship Development And Startup",
                Teacher = "Prof.S.M.SHAIKH",
                Room = "324",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Computer",
                ClassName = "TY-A",
                Batch = "A2",
                Subject = "Software Engineering",
                Teacher = "Prof.S.R.DIPKE",
                Room = "339",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            //THURSDAY COMPUTER
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Computer",
                ClassName = "TY-A",
                Batch = "All",
                Subject = "Cloud Computing",
                Teacher = "Prof.M.M.KAPSE",
                Room = "324",
                Type = "LECTURE",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Computer",
                ClassName = "TY-A",
                Batch = "All",
                Subject = "Operating System",
                Teacher = "Prof.M.S.ANSARI",
                Room = "324",
                Type = "LECTURE",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Computer",
                ClassName = "TY-A",
                Batch = "A1",
                Subject = "LIBRARY",
                Teacher = "--",
                Room = "--",
                Type = "---",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Computer",
                ClassName = "TY-A",
                Batch = "A2",
                Subject = "Software Engineering",
                Teacher = "Prof.S.R.DIPKE",
                Room = "339",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Computer",
                ClassName = "TY-A",
                Batch = "A1",
                Subject = "TG",
                Teacher = "Prof.M.N.PANDAV",
                Room = "324",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Computer",
                ClassName = "FY-A",
                Batch = "A2",
                Subject = "TG",
                Teacher = "Prof.M.S.ANSARI",
                Room = "324",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            //FRIDAY COMPUTER
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Computer",
                ClassName = "TY-A",
                Batch = "All",
                Subject = "Cloud Computing",
                Teacher = "Prof.M.M.KAPSE",
                Room = "324",
                Type = "LECTURE",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Computer",
                ClassName = "TY-A",
                Batch = "All",
                Subject = "Operating System",
                Teacher = "Prof.M.S.ANSARI",
                Room = "324",
                Type = "LECTURE",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Computer",
                ClassName = "TY-A",
                Batch = "All",
                Subject = "Seminar and Project Initiation Course",
                Teacher = "Prof.M.N.PANDAV",
                Room = "324",
                Type = "LECTURE",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Computer",
                ClassName = "TY-A",
                Batch = "All",
                Subject = "Software Engineering",
                Teacher = "Prof.S.R.DIPKE",
                Room = "324",
                Type = "LECTURE",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Computer",
                ClassName = "TY-A",
                Batch = "A1",
                Subject = "Software Engineering",
                Teacher = "Prof.S.R.DIPKE",
                Room = "339",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Computer",
                ClassName = "FY-A",
                Batch = "A2",
                Subject = "Entrepreneurship Development And Startup",
                Teacher = "Prof.S.M.SHAIKH",
                Room = "324",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            //SATURDAY COMPUTER
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Computer",
                ClassName = "TY-A",
                Batch = "A1",
                Subject = "Cloud Computing",
                Teacher = "Prof.M.M.KAPSE",
                Room = "339",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Computer",
                ClassName = "TY-A",
                Batch = "A2",
                Subject = "LIBRARY",
                Teacher = "--",
                Room = "--",
                Type = "---",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Computer",
                ClassName = "TY-A",
                Batch = "All",
                Subject = "Software Engineering",
                Teacher = "Prof.S.R.DIPKE",
                Room = "324",
                Type = "LECTURE",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Computer",
                ClassName = "TY-A",
                Batch = "All",
                Subject = "Operating System",
                Teacher = "Prof.M.S.ANSARI",
                Room = "324",
                Type = "LECTURE",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Computer",
                ClassName = "TY-A",
                Batch = "All",
                Subject = "Seminar and Project Initiation Course",
                Teacher = "Prof.M.N.PANDAV",
                Room = "324",
                Type = "LECTURE",
                StartTime = "13:15",
                EndTime = "14:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Computer",
                ClassName = "FY-A",
                Batch = "A2",
                Subject = "Operating System",
                Teacher = "Prof.M.S.ANSARI",
                Room = "324",
                Type = "LECTURE",
                StartTime = "14:15",
                EndTime = "15:15"
            });
            //TY-CO-B computer
            // MONDAY COMPUTER TY-CO-B
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Computer",
                ClassName = "TY-B",
                Batch = "All",
                Subject = "Software Engineering",
                Teacher = "Prof.S.R.Dipk",
                Room = "310",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Computer",
                ClassName = "TY-B",
                Batch = "All",
                Subject = "Cloud Computing",
                Teacher = "Prof.M.M.Kapse",
                Room = "310",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Computer",
                ClassName = "TY-B",
                Batch = "B1",
                Subject = "Operating System",
                Teacher = "Prof.M.G.Unhale",
                Room = "322",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Computer",
                ClassName = "TY-B",
                Batch = "B2",
                Subject = "Cloud Computing",
                Teacher = "Prof.M.M.Kapse",
                Room = "339",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Computer",
                ClassName = "TY-B",
                Batch = "B1",
                Subject = "TG",
                Teacher = "Prof.M.N.Pandav",
                Room = "314",
                Type = "--",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Computer",
                ClassName = "TY-B",
                Batch = "B2",
                Subject = "Software Engineering",
                Teacher = "Prof.S.S.Pawar",
                Room = "339",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            // TUESDAY COMPUTER TY-CO-B
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Computer",
                ClassName = "TY-B",
                Batch = "All",
                Subject = "Software Engineering",
                Teacher = "Prof.S.R.Dipk",
                Room = "310",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Computer",
                ClassName = "TY-B",
                Batch = "All",
                Subject = "Cloud Computing",
                Teacher = "Prof.M.M.Kapse",
                Room = "310",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Computer",
                ClassName = "TY-B",
                Batch = "B1",
                Subject = "Library",
                Teacher = "--",
                Room = "--",
                Type = "--",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Computer",
                ClassName = "TY-B",
                Batch = "B2",
                Subject = "Entrepreneurship Development And Startups",
                Teacher = "Prof.A.G.Jadhav",
                Room = "--",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Computer",
                ClassName = "TY-B",
                Batch = "B1",
                Subject = "Operating System",
                Teacher = "Prof.M.G.Unhale",
                Room = "310",
                Type = "Lecture",
                StartTime = "13:15",
                EndTime = "14:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Computer",
                ClassName = "TY-B",
                Batch = "All",
                Subject = "SPI",
                Teacher = "Prof.M.N.Pandav",
                Room = "310",
                Type = "Lecture",
                StartTime = "14:15",
                EndTime = "15:15"
            });
            // WEDNESDAY COMPUTER TY-CO-B
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Computer",
                ClassName = "TY-B",
                Batch = "All",
                Subject = "Seminar and Project Initiation Course",
                Teacher = "Prof.M.N.Pandav",
                Room = "310",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Computer",
                ClassName = "TY-B",
                Batch = "All",
                Subject = "Operating System",
                Teacher = "Prof.M.G.Unhale",
                Room = "310",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Computer",
                ClassName = "TY-B",
                Batch = "B1",
                Subject = "Entrepreneurship Development And Startups",
                Teacher = "Prof.A.G.Jadhav",
                Room = "--",
                Type = "--",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Computer",
                ClassName = "TY-B",
                Batch = "B2",
                Subject = "TG",
                Teacher = "Prof.M.M.Kapse",
                Room = "--",
                Type = "--",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Computer",
                ClassName = "TY-B",
                Batch = "B1",
                Subject = "Software Engineering",
                Teacher = "Prof.S.S.Pawar",
                Room = "310",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Computer",
                ClassName = "TY-B",
                Batch = "All",
                Subject = "Library",
                Teacher = "--",
                Room = "--",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            // THURSDAY COMPUTER TY-CO-B
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Computer",
                ClassName = "TY-B",
                Batch = "All",
                Subject = "Software Engineering",
                Teacher = "Prof.S.R.Dipk",
                Room = "310",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Computer",
                ClassName = "TY-B",
                Batch = "All",
                Subject = "Cloud Computing",
                Teacher = "Prof.M.M.Kapse",
                Room = "310",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Computer",
                ClassName = "TY-B",
                Batch = "All",
                Subject = "Operating System",
                Teacher = "Prof.M.G.Unhale",
                Room = "310",
                Type = "Lecture",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Computer",
                ClassName = "TY-B",
                Batch = "All",
                Subject = "Entrepreneurship Development And Startups",
                Teacher = "Prof.A.G.Jadhav",
                Room = "310",
                Type = "Lecture",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Computer",
                ClassName = "TY-B",
                Batch = "All",
                Subject = "Industrial training",
                Teacher = "--",
                Room = "310",
                Type = "--",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            // FRIDAY COMPUTER TY-CO-B
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Computer",
                ClassName = "TY-B",
                Batch = "All",
                Subject = "Operating System",
                Teacher = "Prof.M.G.Unhale",
                Room = "310",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Computer",
                ClassName = "TY-B",
                Batch = "All",
                Subject = "Cloud Computing",
                Teacher = "Prof.M.M.Kapse",
                Room = "310",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Computer",
                ClassName = "TY-B",
                Batch = "B1",
                Subject = "Software Engineering",
                Teacher = "Prof.S.S.Pawar",
                Room = "339",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Computer",
                ClassName = "TY-B",
                Batch = "B2",
                Subject = "Operating System",
                Teacher = "Prof.M.G.Unhale",
                Room = "322",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Computer",
                ClassName = "TY-B",
                Batch = "All",
                Subject = "Industrial training",
                Teacher = "--",
                Room = "310",
                Type = "--",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            // SATURDAY COMPUTER TY-CO-B
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Computer",
                ClassName = "TY-B",
                Batch = "All",
                Subject = "Software Engineering",
                Teacher = "Prof.S.R.Dipke",
                Room = "310",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Computer",
                ClassName = "TY-B",
                Batch = "All",
                Subject = "Operating System",
                Teacher = "Prof.M.G.Unhale",
                Room = "310",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Computer",
                ClassName = "TY-B",
                Batch = "B1",
                Subject = "Cloud Computing",
                Teacher = "Prof.M.M.Kapse",
                Room = "339",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Computer",
                ClassName = "TY-B",
                Batch = "B2",
                Subject = "Software Engineering",
                Teacher = "Prof.S.S.Pawar",
                Room = "337",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Computer",
                ClassName = "TY-B",
                Batch = "All",
                Subject = "Industrial training",
                Teacher = "--",
                Room = "310",
                Type = "--",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            //MONDAY CIVIL
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Civil",
                ClassName = "FY",
                Batch = "All",
                Subject = "Programming in C",
                Teacher = "Prof. Patil",
                Room = "305",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });

            //MONDAY MACHANICAL
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Mechanical",
                ClassName = "FY",
                Batch = "All",
                Subject = "Programming in C",
                Teacher = "Prof. Patil",
                Room = "305",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });

            //MONDAY ELECTRICAL
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Electrical",
                ClassName = "FY-A",
                Batch = "All",
                Subject = "Programming in C",
                Teacher = "Prof. Patil",
                Room = "305",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });

            // AIML FY-A MONDAY 
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "AIML",
                ClassName = "FY-A",
                Batch = "A1",
                Subject = "ENGINEERING GRAPHICS",
                Teacher = "S.D.TALE",
                Room = "--",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "AIML",
                ClassName = "FY-A",
                Batch = "A2",
                Subject = "FUNDAMENTALS OF ICT",
                Teacher = "Prof.P.N.GOPALE",
                Room = "340",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "AIML",
                ClassName = "FY-A",
                Batch = "All",
                Subject = "BASIC MATHEMATICS",
                Teacher = "Prof.S.S,KHANDAGALE",
                Room = "303",
                Type = "LECTURE",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "AIML",
                ClassName = "FY-A",
                Batch = "All",
                Subject = "BASIC MATHEMATICS",
                Teacher = "Prof.N.K.A.",
                Room = "303",
                Type = "LECTURE",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "AIML",
                ClassName = "FY-A",
                Batch = "A1",
                Subject = "ENGINEERING WORKSHOP PRACTICE",
                Teacher = "Prof.V.D.GADEKAR",
                Room = "336",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "AIML",
                ClassName = "FY-A",
                Batch = "A2",
                Subject = "COMMUNICATION SKILLS (ENGLISH)",
                Teacher = "Prof.Y.PATIL",
                Room = "338",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });


            //TUESDAY AIML
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "AIML",
                ClassName = "FY-A",
                Batch = "A1",
                Subject = "ENGINEERING GRAPHICS",
                Teacher = "Prof.S.D.TALE",
                Room = "--",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "AIML",
                ClassName = "FY-A",
                Batch = "A2",
                Subject = "ENGINEERING WORKSHOP PRACTICE",
                Teacher = "Prof.V.D.GADEKAR",
                Room = "336",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "AIML",
                ClassName = "FY-A",
                Batch = "All",
                Subject = "BASIC MATHEMATICS",
                Teacher = "Prof.S.S.KHANDAGALE",
                Room = "303",
                Type = "LECTURE",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "AIML",
                ClassName = "FY-A",
                Batch = "All",
                Subject = "ENGINEERING GRAPHICS",
                Teacher = "Prof. S.D.TALE",
                Room = "303",
                Type = "LECTURE",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "AIML",
                ClassName = "FY-A",
                Batch = "All",
                Subject = "FUNDAMENTALS OF ICT",
                Teacher = "Prof.P.N.GOPALE",
                Room = "303",
                Type = "LECTURE",
                StartTime = "13:15",
                EndTime = "14:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "AIML",
                ClassName = "FY-A",
                Batch = "All",
                Subject = "BASIC SCIENCE-CH",
                Teacher = "Prof.A.A.BHOMBE",
                Room = "303",
                Type = "LECTURE",
                StartTime = "14:15",
                EndTime = "15:15"
            });
            //WEDNESDAY AIML
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "FY-A",
                Batch = "A1",
                Subject = "TG",
                Teacher = "Prof.P.N.GOPALE",
                Room = "303",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "FY-A",
                Batch = "A2",
                Subject = "ENGINEERING GRAPHICS",
                Teacher = "Prof.S.D.TALE",
                Room = "--",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "FY-A",
                Batch = "All",
                Subject = "ENGINEERING GRAPHICS",
                Teacher = "Prof.S.D.TALE",
                Room = "303",
                Type = "LECTURE",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "FY-A",
                Batch = "All",
                Subject = "BASIC MATHEMATICS",
                Teacher = "Prof.S.S.KHANDAGALE ",
                Room = "303",
                Type = "LECTURE",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "FY-A",
                Batch = "All",
                Subject = "BASIC SCIENCE-CH",
                Teacher = "Prof.A.S.KAPALE",
                Room = "303",
                Type = "LECTURE",
                StartTime = "13:15",
                EndTime = "14:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "FY-A",
                Batch = "All",
                Subject = "BASIC SCIENCE-PH",
                Teacher = "Prof.A.A.BHOMBE",
                Room = "303",
                Type = "LECTURE",
                StartTime = "14:15",
                EndTime = "15:15"
            });
            //THURSDAY AIML
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "FY-A",
                Batch = "A1",
                Subject = "BASIC SCIENCE-CH",
                Teacher = "Prof.A.A.BHOMBE",
                Room = "316",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "FY-A",
                Batch = "A2",
                Subject = "BASIC SCIENCE-PH",
                Teacher = "Prof.A.S.KAPALE",
                Room = "304",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "FY-A",
                Batch = "All",
                Subject = "BASIC MATHEMATICS ",
                Teacher = "Prof.N.K.A.",
                Room = "303",
                Type = "LECTURE",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "FY-A",
                Batch = "All",
                Subject = "COMMUNICATION SKILLS (ENGLISH)",
                Teacher = "Prof.Y.PATIL",
                Room = "303",
                Type = "LECTURE",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "FY-A",
                Batch = "A1",
                Subject = "COMMUNICATION SKILLS (ENGLISH)",
                Teacher = "Prof.Y.PATIL",
                Room = "338",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "FY-A",
                Batch = "A2",
                Subject = "ENGINEERING GRAPHICS",
                Teacher = "Prof.S.D.TALE",
                Room = "--",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            //FRIDAY AIML
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "FY-A",
                Batch = "A1",
                Subject = "ENGINEERING WORKSHOP PRACTICE",
                Teacher = "Prof.V.D.Gadekar ",
                Room = "336",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "FY-A",
                Batch = "A2",
                Subject = "BASIC SCIENCE-CH",
                Teacher = "Prof.A.A.BHOMBE ",
                Room = "316",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "FY-A",
                Batch = "All",
                Subject = "FUNDAMENTALS OF ICT",
                Teacher = "Prof.P.N.GOPALE",
                Room = "303",
                Type = "LECTURE",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "FY-A",
                Batch = "All",
                Subject = "COMMUNICATION SKILLS(ENGLISH)",
                Teacher = "Prof.Y.PATIL",
                Room = "303",
                Type = "LECTURE",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "FY-A",
                Batch = "A1",
                Subject = "FUNDAMENTALS OF ICT",
                Teacher = "Prof.P.N.GOPALE",
                Room = "340",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "FY-A",
                Batch = "A2",
                Subject = "TG",
                Teacher = "Prof.S.I.SHAIKH",
                Room = "303",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            //SATURDAY AIML
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "AIML",
                ClassName = "FY-A",
                Batch = "All",
                Subject = "YOGA AND MEDITATION",
                Teacher = "Prof.V.D.GADEKAR",
                Room = "--",
                Type = "LECTURE",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "AIML",
                ClassName = "FY-A",
                Batch = "All",
                Subject = "BASIC MATHEMATICS",
                Teacher = "Prof.S.S.KHANDAGALE",
                Room = "303",
                Type = "LECTURE",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "AIML",
                ClassName = "FY-A",
                Batch = "All",
                Subject = "COMMUNICATION SKILLS(ENGLISH)",
                Teacher = "Prof.Y.PATIL",
                Room = "303",
                Type = "LECTURE",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "AIML",
                ClassName = "FY-A",
                Batch = "All",
                Subject = "BASIC SCIENCE-PH",
                Teacher = "Prof.A.S.KAPALE",
                Room = "303",
                Type = "LECTURE",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "AIML",
                ClassName = "FY-A",
                Batch = "A1",
                Subject = "BASIC SCIENCE-PH",
                Teacher = "Prof.A.S.KAPALE",
                Room = "304",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "AIML",
                ClassName = "FY-A",
                Batch = "A2",
                Subject = "ENGINEERING WORKSHOP PRACTICE",
                Teacher = "V.D.GADEKAR",
                Room = "336",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });

            //MONDAY AIML FY-B
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "AIML",
                ClassName = "FY-B",
                Batch = "All",
                Subject = "BASIC MATHEMATICS",
                Teacher = "Prof.N.K.Awasarmol",
                Room = "303",
                Type = "LECTURE",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "AIML",
                ClassName = "FY-B",
                Batch = "All",
                Subject = "BASIC MATHEMATICS",
                Teacher = "Prof.N.K.Awasarmol",
                Room = "3O3",
                Type = "LECTURE",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "AIML",
                ClassName = "FY-B",
                Batch = "B1",
                Subject = "ENGINEERING GRAPHICS",
                Teacher = "Prof.S.P.JADHAV",
                Room = "--",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "AIML",
                ClassName = "FY-B",
                Batch = "B2",
                Subject = "ENGINEERING WORKSHOP PRACTICE",
                Teacher = "Prof.V.D.GADEKAR",
                Room = "336",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "AIML",
                ClassName = "FY-B",
                Batch = "B1",
                Subject = "TG",
                Teacher = "Prof.A.S.KAPALE",
                Room = "303",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "AIML",
                ClassName = "FY-B",
                Batch = "B2",
                Subject = "FUNDAMENTALS OF ICT",
                Teacher = "Prof.P.N.GOPALE",
                Room = "340",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });

            //TUESDAY AIML
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "AIML",
                ClassName = "FY-B",
                Batch = "All",
                Subject = "BASIC SCIENCE-CH",
                Teacher = "Prof.A.A.BHOMBE",
                Room = "303",
                Type = "LECTURE",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "AIML",
                ClassName = "FY-B",
                Batch = "All",
                Subject = "BASIC MATHEMATICS",
                Teacher = "Prof.N.K.Awasarmol",
                Room = "303",
                Type = "LECTURE",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "AIML",
                ClassName = "FY-B",
                Batch = "B1",
                Subject = "BASIC SCIENCE-CH",
                Teacher = "Prof.A.A.BHOMBE",
                Room = "316",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "AIML",
                ClassName = "FY-B",
                Batch = "B2",
                Subject = "ENGINEERING WORKSHOP PRACTICE",
                Teacher = "Prof.V.D.GADEKAR",
                Room = "336",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "AIML",
                ClassName = "FY-B",
                Batch = "All",
                Subject = "COMMUNICATION SKILLS (ENGLISH)",
                Teacher = "Prof.P.B.JAYBHAYE",
                Room = "333",
                Type = "LECTURE",
                StartTime = "13:15",
                EndTime = "14:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "AIML",
                ClassName = "FY-B",
                Batch = "All",
                Subject = "FUNDAMENTALS OF ICT",
                Teacher = "Prof.P.N.GOPALE",
                Room = "333",
                Type = "LECTURE",
                StartTime = "14:15",
                EndTime = "15:15"
            });

            //WEDNESDAY AIML
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "FY-B",
                Batch = "All",
                Subject = "BASIC MATHEMATICS",
                Teacher = "Prof.N.K.Awasarmol",
                Room = "303",
                Type = "LECTURE",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "FY-B",
                Batch = "All",
                Subject = "BASIC MATHEMATICS",
                Teacher = "Prof.N.K.Awasarmol",
                Room = "303",
                Type = "LECTURE",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "FY-B",
                Batch = "B1",
                Subject = "ENGINEERING GRAPHICS",
                Teacher = "Prof.S.P.JADHAV",
                Room = "DH-1",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "FY-B",
                Batch = "B2",
                Subject = "TG",
                Teacher = "Prof.N.K.Awasarmol",
                Room = "303",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "FY-B",
                Batch = "B1",
                Subject = "ENGINEERING WORKSHOP PRACTICE",
                Teacher = "Prof.V.D.GADEKAR",
                Room = "336",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "FY-B",
                Batch = "B2",
                Subject = "ENGINEERING GRAPHICS",
                Teacher = "Prof.S.P.JADHAV",
                Room = "DH-1",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });

            //THURSDAY AIML
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "FY-B",
                Batch = "B1",
                Subject = "FUNDAMENTALS OF ICT",
                Teacher = "Prof.P.N.GOPALE",
                Room = "340",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "FY-B",
                Batch = "B2",
                Subject = "COMMUNICATION SKILLS (ENGLISH)",
                Teacher = "Prof.P.B.JAYBHAYE",
                Room = "338",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "FY-B",
                Batch = "All",
                Subject = "COMMUNICATION SKILLS (ENGLISH) ",
                Teacher = "Prof.P.B.JAYBHAYE",
                Room = "333",
                Type = "LECTURE",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "FY-B",
                Batch = "All",
                Subject = "BASIC MATHEMATICS",
                Teacher = "Prof.N.K.Awasarmol",
                Room = "333",
                Type = "LECTURE",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "FY-B",
                Batch = "All",
                Subject = "BASIC SCIENCE-PH",
                Teacher = "Prof.A.S.KAPALE",
                Room = "303",
                Type = "LECTURE",
                StartTime = "13:15",
                EndTime = "14:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "FY-B",
                Batch = "All",
                Subject = "BASIC SCIENCE-PH",
                Teacher = "Prof.A.S.KAPALE",
                Room = "303",
                Type = "LECTURE",
                StartTime = "14:15",
                EndTime = "15:15"
            });


            //FRIDAY AIML
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "FY-B",
                Batch = "B1",
                Subject = "BASIC SCIENCE-PH",
                Teacher = "Prof.A.S. KAPALE",
                Room = "304",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "FY-B",
                Batch = "B2",
                Subject = "ENGINEERING GRAPHICS",
                Teacher = "Prof.S.P.JADHAV ",
                Room = "DH-1",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "FY-B",
                Batch = "All",
                Subject = "BASIC SCIENCE-PH",
                Teacher = "Prof.A.A.BHOMBE",
                Room = "333",
                Type = "LECTURE",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "FY-B",
                Batch = "All",
                Subject = "FUNDAMENTALS OF ICT",
                Teacher = "Prof.P.N.GOPALE",
                Room = "333",
                Type = "LECTURE",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "FY-B",
                Batch = "B1",
                Subject = "ENGINEERING WORKSHOP PRACTICE",
                Teacher = "Prof.V.D.GADEKAR",
                Room = "336",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "FY-B",
                Batch = "B2",
                Subject = "BASIC SCIENCE-PH",
                Teacher = "Prof.A.S.KAPALE",
                Room = "304",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            //SATURDAY AIML
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "AIML",
                ClassName = "FY-B",
                Batch = "All",
                Subject = "YOGA AND MEDITATION",
                Teacher = "Prof.V.D.GADEKAR",
                Room = "--",
                Type = "LECTURE",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "AIML",
                ClassName = "FY-B",
                Batch = "All",
                Subject = "ENGINEERING GRAPHICS",
                Teacher = "Prof.S.P.JADHAV",
                Room = "333",
                Type = "LECTURE",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "AIML",
                ClassName = "FY-B",
                Batch = "All",
                Subject = "ENGINEERING GRAPHICS",
                Teacher = "Prof.S.P.JADHAV",
                Room = "333",
                Type = "LECTURE",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "AIML",
                ClassName = "FY-B",
                Batch = "All",
                Subject = "COMMUNICATION SKILLS (ENGLISH)",
                Teacher = "Prof.P.B.JAYBHAYE",
                Room = "333",
                Type = "LECTURE",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "AIML",
                ClassName = "FY-B",
                Batch = "B1",
                Subject = "COMMUNICATION SKILLS (ENGLISH)",
                Teacher = "Prof.P.B.JAYBHAYE",
                Room = "338",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "AIML",
                ClassName = "FY-B",
                Batch = "B2",
                Subject = "BASIC SCIENCE-CH",
                Teacher = "Prof.A.A.BHOMBE",
                Room = "316",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });

            //MONDAY AIML SY A
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "A1",
                Subject = "STATISTICAL MODELLING FOR MACHINE LEARNING",
                Teacher = "V.R.JALLEWAR",
                Room = "EX-12",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "A2",
                Subject = "DATA STRUCTURE USING PYTHON",
                Teacher = "R.V.DEOLALIKAR",
                Room = "EX-14",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "A3",
                Subject = "DATA STORY TELLING AND VISUALIZATION",
                Teacher = "R.V.DEOLALIKAR",
                Room = "EX-13",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "A1",
                Subject = "DATABASE MANAGEMENT SYSTEM",
                Teacher = "S.A.AASALKAR",
                Room = "EX-14",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "A2",
                Subject = "STATISTICAL MODELLING FOR MACHINE LEARNING",
                Teacher = "V.R.JALLEWAR",
                Room = "EX-12",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "A3",
                Subject = "DATA STORY TELLING AND VISUALIZATION",
                Teacher = "R.V.DEOLALIKAR",
                Room = "340",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "All",
                Subject = "DIGITAL TECHNIQUES",
                Teacher = "S.S.KHAN",
                Room = "335",
                Type = "Lecture",
                StartTime = "13:15",
                EndTime = "14:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "All",
                Subject = "DATABASE MANAGEMENT SYSTEM",
                Teacher = "S.A.AASALKAR",
                Room = "335",
                Type = "Lecture",
                StartTime = "14:15",
                EndTime = "15:15"
            });
            //TUESDAY 
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "All",
                Subject = "DATABASE MANAGEMENT SYSTEM",
                Teacher = "S.A.AASALKAR",
                Room = "333",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "All",
                Subject = "DIGITAL TECHNIQUES",
                Teacher = "S.S.KHAN",
                Room = "333",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "A1",
                Subject = "STATISTICAL MODELLING FOR MACHINE LEARNING",
                Teacher = "V.R.JALLEWAR",
                Room = "EX-12",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "A2",
                Subject = "DATA STRUCTURE USING PYTHON",
                Teacher = "R.V.DEOLALIKAR",
                Room = "340",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "A3",
                Subject = "DATABASE MANAGEMENT SYSTEM",
                Teacher = "S.A.AASALKAR",
                Room = "EX-14",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "A1",
                Subject = "DATABASE MANAGEMENT SYSTEM",
                Teacher = "S.A.AASALKAR",
                Room = "EX-14",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "A2",
                Subject = "TG",
                Teacher = "M.U.RATHOD",
                Room = "EX-14",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "A3",
                Subject = "DATA STRUCTURE USING PYTHON",
                Teacher = "R.V.DEOLALIKAR",
                Room = "340",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });

            //WEDNESDAY
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "A1",
                Subject = "DATA STRUCTURE USING PYTHON",
                Teacher = "R.V.DEOLALIKAR",
                Room = "EX-14",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "A2",
                Subject = "STATISTICAL MODELLING FOR MACHINE LEARNING",
                Teacher = "V.R.JALLEWAR",
                Room = "EX-12",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "A3",
                Subject = "DATABASE MANAGEMENT SYSTEM",
                Teacher = "S.A.AASALKAR",
                Room = "EX-13",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "All",
                Subject = "STATISTICAL MODELLING FOR MACHINE LEARNING",
                Teacher = "V.R.JALLEWAR",
                Room = "333",
                Type = "Lecture",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "All",
                Subject = "DATABASE MANAGEMENT SYSTEM",
                Teacher = "S.A.AASALKAR",
                Room = "333",
                Type = "Lecture",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "All",
                Subject = "STATISTICAL MODELLING FOR MACHINE LEARNING (TUTORIAL)",
                Teacher = "V.R.JALLEWAR",
                Room = "333",
                Type = "Lecture",
                StartTime = "13:15",
                EndTime = "14:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "All",
                Subject = "DATA STRUCTURE USING PYTHON",
                Teacher = "R.V.DEOLALIKAR",
                Room = "333",
                Type = "Lecture",
                StartTime = "14:15",
                EndTime = "15:15"
            });


            //THURSDAY 
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "All",
                Subject = "DATA STRUCTURE USING PYTHON",
                Teacher = "R.V.DEOLALIKAR",
                Room = "333",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "All",
                Subject = "DIGITAL TECHNIQUES",
                Teacher = "S.S.KHAN",
                Room = "333",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "A1",
                Subject = "TG",
                Teacher = "S.S.KHAN",
                Room = "333",
                Type = "--",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "A2",
                Subject = "DIGITAL TECHNIQUES",
                Teacher = "P.N.GOPALE",
                Room = "330-B",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "A3",
                Subject = "TG",
                Teacher = "R.V.DEOLALIKAR",
                Room = "--",
                Type = "--",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "A1",
                Subject = "DATA STRUCTURE USING PYTHON",
                Teacher = "R.V.DEOLALIKAR",
                Room = "340",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "A2",
                Subject = "DATA STORY TELLING AND VISUALIZATION",
                Teacher = "M.U.RATHOD",
                Room = "EX-13",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });

            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "A3",
                Subject = "DIGITAL TECHNIQUES",
                Teacher = "P.N.GOPALE",
                Room = "330-B",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });


            //FRIDAY
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "All",
                Subject = " DATA STORY TELLING AND VISUALIZATION",
                Teacher = "M.U.RATHOD",
                Room = "334",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "All",
                Subject = "DATA STRUCTURE USING PYTHON",
                Teacher = "R.V.DEOLALIKAR",
                Room = "334",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });

            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "All",
                Subject = "STATISTICAL MODELLING FOR MACHINE LEARNING",
                Teacher = "V.R.JALLEWAR",
                Room = "334",
                Type = "Lecture",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "All",
                Subject = "DIGITAL TECHNIQUES",
                Teacher = "S.S.KHAN",
                Room = "334",
                Type = "Lecture",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "A1",
                Subject = "DATA STORY TELLING AND VISUALIZATION",
                Teacher = "M.U.RATHOD",
                Room = "EX-13",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "A2",
                Subject = "DATABASE MANAGEMENT SYSTEM",
                Teacher = "S.A.AASALKAR",
                Room = "EX-14",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "A3",
                Subject = "STATISTICAL MODELLING FOR MACHINE LEARNING",
                Teacher = "V.R.JALLEWAR",
                Room = "EX-12",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            //SATURDAY 
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "A1",
                Subject = "DIGITAL TECHNIQUES",
                Teacher = "P.N.GOPALE",
                Room = "330-B",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "A2",
                Subject = "DATABASE MANAGEMENT SYSTEM",
                Teacher = "S.A.AASALKAR",
                Room = "EX-14",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "A3",
                Subject = "STATISTICAL MODELLING FOR MACHINE LEARNING",
                Teacher = "V.R.JALLEWAR",
                Room = "EX-12",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "All",
                Subject = "STATISTICAL MODELLING FOR MACHINE LEARNING",
                Teacher = "V.R.JALLEWAR",
                Room = "334",
                Type = "Lecture",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "All",
                Subject = " DATA STORY TELLING AND VISUALIZATION",
                Teacher = "M.U.RATHOD",
                Room = "334",
                Type = "Lecture",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "All",
                Subject = "ESSENCE OF INDIAN CONSTITUTION",
                Teacher = "M.U.RATHOD",
                Room = "334",
                Type = "Lecture",
                StartTime = "13:15",
                EndTime = "14:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "AIML",
                ClassName = "SY-A",
                Batch = "All",
                Subject = "DATABASE MANAGEMENT SYSTEM (tutorial)",
                Teacher = "S.A.AASALKAR",
                Room = "334",
                Type = "Lecture",
                StartTime = "14:15",
                EndTime = "15:15"
            });
            //MONDAY AIML SY B
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "All",
                Subject = "DATA STRUCTURE USING PYTHON",
                Teacher = "W.R.SHAIKH",
                Room = "335",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "All",
                Subject = "DATABASE MANAGEMENT SYSTEM",
                Teacher = "S.R.KALEGAOKAR",
                Room = "335",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "All",
                Subject = "DIGITAL TECHNIQUES",
                Teacher = "S.S.KHAN",
                Room = "335",
                Type = "Lecture",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "All",
                Subject = "DATA STORY TELLING AND VISUALIZATION",
                Teacher = "M.U.RATHOD",
                Room = "335",
                Type = "Lecture",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "B1",
                Subject = "DATA STRUCTURE USING PYTHON",
                Teacher = "W.R.SHAIKH",
                Room = "EX-13",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "B2",
                Subject = "STATISTICAL MODELLING FOR MACHINE LEARNING",
                Teacher = "S.I.SHAIKH",
                Room = "EX-12",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });

            //TUESDAY
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "B1",
                Subject = "STATISTICAL MODELLING FOR MACHINE LEARNING",
                Teacher = "S.I.SHAIKH",
                Room = "EX-12",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "B2",
                Subject = "DATA STORY TELLING AND VISUALIZATION",
                Teacher = "M.U.RATHOD",
                Room = "EX-13",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });

            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "B3",
                Subject = "DATA STRUCTURE USING PYTHON",
                Teacher = "W.R.SHAIKH",
                Room = "340",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "All",
                Subject = "ESSENCE OF INDIAN CONSTITUTION",
                Teacher = "M.U.RATHOD",
                Room = "333",
                Type = "Lecture",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "All",
                Subject = "DATA STRUCTURE USING PYTHON",
                Teacher = "W.R.SHAIKH",
                Room = "333",
                Type = "Practical",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "All",
                Subject = "STATISTICAL MODELLING FOR MACHINE LEARNING",
                Teacher = "V.R.JALLEWAR",
                Room = "334",
                Type = "Lecture",
                StartTime = "13:15",
                EndTime = "14:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "All",
                Subject = "DATABASE MANAGEMENT SYSTEM",
                Teacher = "S.R.KALEGAOKAR",
                Room = "334",
                Type = "Lecture",
                StartTime = "14:15",
                EndTime = "15:15"
            });

            //WEDNESDAY
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "All",
                Subject = "DATA STRUCTURE USING PYTHON",
                Teacher = "W.R.SHAIKH",
                Room = "334",
                StartTime = "08:15",
                EndTime = "09:15",
                Type = "Lecture",
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "All",
                Subject = "DIGITAL TECHNIQUES",
                Teacher = "S.S.KHAN",
                Room = "334",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "B1",
                Subject = "DATABASE MANAGEMENT SYSTEM",
                Teacher = "S.R.KALEGAOKAR",
                Room = "EX-14",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "B2",
                Subject = "DATA STRUCTURE USING PYTHON",
                Teacher = "W.R.SHAIKH",
                Room = "340",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });

            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "B3",
                Subject = "STATISTICAL MODELLING FOR MACHINE LEARNING",
                Teacher = "S.I.SHAIKH",
                Room = "EX-12",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "B1",
                Subject = "STATISTICAL MODELLING FOR MACHINE LEARNING",
                Teacher = "S.I.SHAIKH",
                Room = "EX-12",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "B2",
                Subject = "DATABASE MANAGEMENT SYSTEM",
                Teacher = "S.R.KALEGAOKAR",
                Room = "EX-14",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "B3",
                Subject = "DIGITAL TECHNIQUES",
                Teacher = "P.N.GOPALE",
                Room = "330-B",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            //THURSDAY 

            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "B1",
                Subject = "DATA STORY TELLING AND VISUALIZATION",
                Teacher = "M.U.RATHOD",
                Room = "EX-13",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });

            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "B2",
                Subject = "TG ",
                Teacher = "W.R.SHAIKH",
                Room = "--",
                Type = "--",
                StartTime = "08:15",
                EndTime = "10:15"
            });

            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "B3",
                Subject = "DATABASE MANAGEMENT SYSTEM",
                Teacher = "S.R.KALEGAOKAR",
                Room = "EX-14",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });

            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "B1",
                Subject = "DATA STRUCTURE USING PYTHON",
                Teacher = "W.R.SHAIKH",
                Room = "340",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });

            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "B2",
                Subject = "DATABASE MANAGEMENT SYSTEM",
                Teacher = "S.R.KALEGAOKAR",
                Room = "EX-14",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });

            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "B3",
                Subject = "STATISTICAL MODELLING FOR MACHINE LEARNING",
                Teacher = "S.I.SHAIKH",
                Room = "EX-12",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });

            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "All",
                Subject = "DATABASE MANAGEMENT SYSTEM",
                Teacher = "S.R.KALEGAOKAR",
                Room = "334",
                Type = "Lecture",
                StartTime = "13:15",
                EndTime = "14:15"
            });

            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "All",
                Subject = "STATISTICAL MODELLING FOR MACHINE LEARNING",
                Teacher = "V.R.JALLEWAR",
                Room = "334",
                Type = "Lecture",
                StartTime = "14:15",
                EndTime = "15:15"
            });

            //FRIDAY
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "B1",
                Subject = "DIGITAL TECHNIQUES",
                Teacher = "P.N.GOPALE",
                Room = "330-B",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });

            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "B2",
                Subject = "DATA STRUCTURE USING PYTHON",
                Teacher = "W.R.SHAIKH",
                Room = "340",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });

            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "B3",
                Subject = "TG ",
                Teacher = "V.R..JALLEWAR",
                Room = "--",
                Type = "--",
                StartTime = "08:15",
                EndTime = "10:15"
            });

            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "B1",
                Subject = "DATABASE MANAGEMENT SYSTEM",
                Teacher = "S.R.KALEGAOKAR",
                Room = "EX-14",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "12:00"
            });

            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "All",
                Subject = "STATISTICAL MODELLING FOR MACHINE LEARNING",
                Teacher = "S.I.SHAIKH",
                Room = "EX-12",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "12:00"
            });

            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "B3",
                Subject = "DATA STORY TELLING AND VISUALIZATION",
                Teacher = "M.U.RATHOD",
                Room = "EX-13",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "12:00"
            });

            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "All",
                Subject = "DATA STRUCTURE USING PYTHON",
                Teacher = "W.R.SHAIKH",
                Room = "334",
                Type = "Lecture",
                StartTime = "14:15",
                EndTime = "15:15"
            });

            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "All",
                Subject = "DIGITAL TECHNIQUES",
                Teacher = "S.S.KHAN",
                Room = "334",
                Type = "Lecture",
                StartTime = "13:15",
                EndTime = "14:15"
            });

            //SATURDAY 
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "All",
                Subject = "DATABASE MANAGEMENT SYSTEM (TUTORIEL)",
                Teacher = "S.R.KALEGAOKAR",
                Room = "335",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });

            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "All",
                Subject = "DATA STORY TELLING AND VISUALIZATION",
                Teacher = "M.U.RATHOD",
                Room = "335",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });

            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "B1",
                Subject = "TG ",
                Teacher = "S.R.KALEGAOKAR",
                Room = "--",
                Type = "--",
                StartTime = "11:00",
                EndTime = "13:00"
            });

            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "B2",
                Subject = "DIGITAL TECHNIQUES",
                Teacher = "P.N.GOPALE",
                Room = "330-B",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });

            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "B3",
                Subject = "DATA STRUCTURE USING PYTHON",
                Teacher = "W.R.SHAIKH",
                Room = "340",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });

            timetableData.Add(new Timetable
            {
                Day = "Satuday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "All",
                Subject = "STATISTICAL MODELLING FOR MACHINE LEARNING",
                Teacher = "V.R.JALLEWAR",
                Room = "335",
                Type = "Lecture",
                StartTime = "13:15",
                EndTime = "14:15"
            });

            timetableData.Add(new Timetable
            {
                Day = "Satuday",
                Department = "AIML",
                ClassName = "SY-B",
                Batch = "All",
                Subject = "STATISTICAL MODELLING FOR MACHINE LEARNING(TUTORIEL)",
                Teacher = "V.R.JALLEWAR",
                Room = "335",
                Type = "Lecture",
                StartTime = "14:15",
                EndTime = "15:15"
            });


            //MONDAY AIML TY A
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "All",
                Subject = "CLOUD COMPUTING FOR DATA SCIENCE",
                Teacher = "T.A.GAVHAL",
                Room = "334",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "All",
                Subject = "OPERATING SYSTEM",
                Teacher = "G.B.KALE",
                Room = "334",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "All",
                Subject = "AI & ML ALGORITHM",
                Teacher = "R.B.JADHAV",
                Room = "334",
                Type = "Lecture",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "All",
                Subject = "CLOUD COMPUTING FOR DATA SCIENCE",
                Teacher = "T.A.GAVHAL",
                Room = "334",
                Type = "Lecture",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "A1,A2,A3",
                Subject = "SPORTS+ITR REVIEW",
                Teacher = "--",
                Room = "--",
                Type = "--",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            //TUESDAY 
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "All",
                Subject = "CLOUD COMPUTING FOR DATA SCIENCE",
                Teacher = "T.A.GAVHAL",
                Room = "334",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "All",
                Subject = "OPERATING SYSTEM",
                Teacher = "G.B.KALE",
                Room = "334",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "All",
                Subject = "AI & ML ALGORITHM",
                Teacher = "R.B.JADHAV",
                Room = "334",
                Type = "Lecture",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "All",
                Subject = "AI & ML ALGORITHM",
                Teacher = "R.B.JADHAV",
                Room = "334",
                Type = "Lecture",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "All",
                Subject = "SEMINAR AND PROJECT INITIATION COURSE",
                Teacher = "G.B.KALE",
                Room = "335",
                Type = "Lecture",
                StartTime = "13:00",
                EndTime = "14:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "All",
                Subject = "CLOUD COMPUTING FOR DATA SCIENCE",
                Teacher = "T.A.GAVHAL",
                Room = "335",
                Type = "Lecture",
                StartTime = "14:15",
                EndTime = "15:15"
            });
            //WEDNESDAY 
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "All",
                Subject = "CLOUD COMPUTING FOR DATA SCIENCE",
                Teacher = "T.A.GAVHAL",
                Room = "335",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "All",
                Subject = "OPERATING SYSTEM",
                Teacher = "G.B.KALE",
                Room = "335",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "A1",
                Subject = "OPERATING SYSTEM",
                Teacher = "G.B.KALE",
                Room = "336",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "A2",
                Subject = "ENTREPRENEURSHIP DEVELOPMENT AND STARTUPS",
                Teacher = "R.V.DEOLALIKAR",
                Room = "SEMINAR HALL",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "A3",
                Subject = "SPORT",
                Teacher = "--",
                Room = "",
                Type = "--",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "All",
                Subject = "AI & ML ALGORITHM",
                Teacher = "R.B.JADHAV",
                Room = "335",
                Type = "Lecture",
                StartTime = "13:15",
                EndTime = "14:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "All",
                Subject = "OPERATING SYSTEM",
                Teacher = "G.B.KALE",
                Room = "335",
                Type = "Lecture",
                StartTime = "13:15",
                EndTime = "14:15"
            });
            //THURSDAY
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "A1",
                Subject = "AI & ML ALGORITHM",
                Teacher = "S.I.SHAIKH",
                Room = "EX-12",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "A2",
                Subject = "CLOUD COMPUTING FOR DATA SCIENCE",
                Teacher = "T.A.GAVHAL",
                Room = "336",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "A3",
                Subject = "LIBRARY",
                Teacher = "--",
                Room = "--",
                Type = "---",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "All",
                Subject = "AI & ML ALGORITHM",
                Teacher = "R.B.JADHAV",
                Room = "335",
                Type = "Lecture",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "All",
                Subject = "OPERATING SYSTEM",
                Teacher = "G.B.KALE",
                Room = "335",
                Type = "Lecture",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "A1",
                Subject = "AI & ML ALGORITHM",
                Teacher = "S.I.SHAIKH",
                Room = "EX-12",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "A2",
                Subject = "SPORT",
                Teacher = "",
                Room = "--",
                Type = "--",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "A3",
                Subject = "OPERATING SYSTEM",
                Teacher = "G.B.KALE",
                Room = "336",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            //FRIDAY 
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "A1",
                Subject = "LIBRARY",
                Teacher = "--",
                Room = "--",
                Type = "---",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "A2",
                Subject = "AI & ML ALGORITHM",
                Teacher = "S.I.SHAIKH",
                Room = "EX-12",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "A3",
                Subject = "CLOUD COMPUTING FOR DATA SCIENCE",
                Teacher = "T.A.GAVHAL",
                Room = "EX-14",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "A1",
                Subject = "TG",
                Teacher = "T.A.GAVHAL",
                Room = "--",
                Type = "---",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "A2",
                Subject = "OPERATING SYSTEM",
                Teacher = "G.B.KALE",
                Room = "336",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "A3",
                Subject = "ENTREPRENEURSHIP DEVELOPMENT AND STARTUPS",
                Teacher = "R.V.DEOLALIKAR",
                Room = "SEMINAR HALL",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "All",
                Subject = "AI & ML ALGORITHM",
                Teacher = "R.B.JADHAV",
                Room = "333",
                Type = "Lecture",
                StartTime = "13:15",
                EndTime = "14:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "All",
                Subject = "OPERATING SYSTEM",
                Teacher = "G.B.KALE",
                Room = "335",
                Type = "Lecture",
                StartTime = "14:15",
                EndTime = "15:15"
            });
            //SATURDAY 
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "A1",
                Subject = "ENTREPRENEURSHIP DEVELOPMENT AND STARTUPS",
                Teacher = "R.V.DEOLALIKAR",
                Room = "SEMINAR HALL",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "A2",
                Subject = "TG",
                Teacher = "R.B.JADHAV",
                Room = "--",
                Type = "---",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "A3",
                Subject = "AI & ML ALGORITHM",
                Teacher = "S.I.SHAIKH",
                Room = "EX-13",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "A1",
                Subject = "SPORT",
                Teacher = "",
                Room = "--",
                Type = "--",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "A2",
                Subject = "AI & ML ALGORITHM",
                Teacher = "S.I.SHAIKH",
                Room = "EX-12",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "A3",
                Subject = "TG",
                Teacher = "G.B.KALE",
                Room = "--",
                Type = "---",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "A1",
                Subject = "CLOUD COMPUTING FOR DATA SCIENCE",
                Teacher = "T.A.GAVHAL",
                Room = "EX-14",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "A2",
                Subject = "LIBRARY",
                Teacher = "--",
                Room = "--",
                Type = "---",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "AIML",
                ClassName = "TY-A",
                Batch = "A3",
                Subject = "AI & ML ALGORITHM",
                Teacher = "S.I.SHAIKH",
                Room = "EX-12",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            //MONDAY AIML TY B
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "AIML",
                ClassName = "TY-B",
                Batch = "All",
                Subject = "OPERATING SYSTEM",
                Teacher = "S.S.KHAN",
                Room = "333",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "AIML",
                ClassName = "TY-B",
                Batch = "All",
                Subject = "AI & ML ALGORITHM",
                Teacher = "R.B.JADHAV",
                Room = "334",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "AIML",
                ClassName = "TY-B",
                Batch = "All",
                Subject = "CLOUD COMPUTING FOR DATA SCIENCE",
                Teacher = "T.A.GAVHAL",
                Room = "334",
                Type = "Lecture",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "AIML",
                ClassName = "TY-B",
                Batch = "All",
                Subject = "ENTREPRENEURSHIP DEVELOPMENT AND STARTUPS",
                Teacher = "W.R.SHAIKH",
                Room = "SEMINAR HALL",
                Type = "Lecture",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "AIML",
                ClassName = "TY-B",
                Batch = "All",
                Subject = "AI & ML ALGORITHM",
                Teacher = "R.B.JADHAV",
                Room = "333",
                Type = "Lecture",
                StartTime = "13:15",
                EndTime = "14:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "AIML",
                ClassName = "TY-B",
                Batch = "All",
                Subject = "OPERATING SYSTEM",
                Teacher = "S.S.KHAN",
                Room = "333",
                Type = "Lecture",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            //TUESDAY 
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "AIML",
                ClassName = "TY-B",
                Batch = "All",
                Subject = "AI & ML ALGORITHM",
                Teacher = "R.B.JADHAV",
                Room = "335",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "AIML",
                ClassName = "TY-B",
                Batch = "All",
                Subject = "SEMINAR AND PROJECT INITIATION COURSE",
                Teacher = "R.B.JADHAV",
                Room = "335",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "AIML",
                ClassName = "TY-B",
                Batch = "All",
                Subject = "CLOUD COMPUTING FOR DATA SCIENCE",
                Teacher = "T.A.GAVHAL",
                Room = "335",
                Type = "Lecture",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "AIML",
                ClassName = "TY-B",
                Batch = "All",
                Subject = "CLOUD COMPUTING FOR DATA SCIENCE",
                Teacher = "T.A.GAVHAL",
                Room = "335",
                Type = "Lecture",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "AIML",
                ClassName = "TY-B",
                Batch = "B1",
                Subject = "AI & ML ALGORITHM",
                Teacher = "R.B.JADHAV",
                Room = "EX-13",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "AIML",
                ClassName = "TY-B",
                Batch = "B2",
                Subject = "OPERATING SYSTEM",
                Teacher = "S.S.KHAN",
                Room = "336",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            //WEDNESDAY 
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "TY-B",
                Batch = "All",
                Subject = "OPERATING SYSTEM",
                Teacher = "S.S.KHAN",
                Room = "333",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "TY-B",
                Batch = "All",
                Subject = "CLOUD COMPUTING FOR DATA SCIENCE",
                Teacher = " T.A.GAVHAL",
                Room = "333",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "TY-B",
                Batch = "B1",
                Subject = "OPERATING SYSTEM",
                Teacher = "S.S.KHAN",
                Room = "EX-13",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "TY-B",
                Batch = "B2",
                Subject = "Library",
                Teacher = "--",
                Room = "---",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "TY-B",
                Batch = "All",
                Subject = "OPERATING SYSTEM",
                Teacher = "S.S.KHAN",
                Room = "334",
                Type = "Lecture",
                StartTime = "13:15",
                EndTime = "14:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "AIML",
                ClassName = "TY-B",
                Batch = "All",
                Subject = "OPERATING SYSTEM",
                Teacher = "S.S.KHAN",
                Room = "334",
                Type = "Lecture",
                StartTime = "14:15",
                EndTime = "15:15"
            });

            //THURSDAY
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "TY-B",
                Batch = "B1",
                Subject = "SPORTS",
                Teacher = "--",
                Room = "--",
                Type = "---",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "TY-B",
                Batch = "B2",
                Subject = "TG",
                Teacher = "V.D.G",
                Room = "--",
                Type = "---",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "TY-B",
                Batch = "All",
                Subject = "CLOUD COMPUTING FOR DATA SCIENCE",
                Teacher = "T.A.GAVHAL",
                Room = "334",
                Type = "Lecture",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "TY-B",
                Batch = "All",
                Subject = "OPERATING SYSTEM",
                Teacher = "S.S.KHAN",
                Room = "334",
                Type = "Lecture",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "TY-B",
                Batch = "All",
                Subject = "AI & ML ALGORITHM",
                Teacher = "R.B.JADHAV",
                Room = "334",
                Type = "Lecture",
                StartTime = "13:15",
                EndTime = "14:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "AIML",
                ClassName = "TY-B",
                Batch = "All",
                Subject = "OPERATING SYSTEM",
                Teacher = "S.S.KHAN",
                Room = "334",
                Type = "Lecture",
                StartTime = "14:15",
                EndTime = "15:15"
            });

            //FRIDAY 

            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "TY-B",
                Batch = "B1",
                Subject = "TG",
                Teacher = "S.S.KHAN",
                Room = "--",
                Type = "---",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "TY-B",
                Batch = "B2",
                Subject = "AI & ML ALGORITHM",
                Teacher = "R.B.JADHAV",
                Room = "EX-13",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "TY-B",
                Batch = "B1",
                Subject = "LIBRARY",
                Teacher = "--",
                Room = "--",
                Type = "---",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "TY-B",
                Batch = "B2",
                Subject = "SPORTS",
                Teacher = "--",
                Room = "--",
                Type = "---",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "TY-B",
                Batch = "All",
                Subject = "AI & ML ALGORITHM",
                Teacher = "R.B.JADHAV",
                Room = "333",
                Type = "Lecture",
                StartTime = "13:15",
                EndTime = "14:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "AIML",
                ClassName = "TY-B",
                Batch = "All",
                Subject = "OPERATING SYSTEM",
                Teacher = "S.S.KHAN",
                Room = "333",
                Type = "Lecture",
                StartTime = "14:15",
                EndTime = "15:15"
            });

            //SATURDAY 
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "AIML",
                ClassName = "TY-B",
                Batch = "B1",
                Subject = "CLOUD COMPUTING FOR DATA SCIENCE",
                Teacher = "T.A.GAVHAL",
                Room = "336",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "AIML",
                ClassName = "TY-B",
                Batch = "B2",
                Subject = "ENTREPRENEURSHIP DEVELOPMENT AND STARTUPS",
                Teacher = "W.R.SHAIKH",
                Room = "340",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "AIML",
                ClassName = "TY-B",
                Batch = "B1",
                Subject = "AI & ML ALGORITHM",
                Teacher = "R.B.JADHAV",
                Room = "EX-13",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "AIML",
                ClassName = "TY-B",
                Batch = "B2",
                Subject = "CLOUD COMPUTING FOR DATA SCIENCE",
                Teacher = "T.A.GAVHAL",
                Room = "336",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "AIML",
                ClassName = "TY-B",
                Batch = "B1",
                Subject = "ENTREPRENEURSHIP DEVELOPMENT AND STARTUPS",
                Teacher = "W.R.SHAIKH",
                Room = "340",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "AIML",
                ClassName = "TY-B",
                Batch = "B2",
                Subject = "AI & ML ALGORITHM",
                Teacher = "R.B.JADHAV",
                Room = "EX-13",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });


            //MONDAY ELECTRICAL ENGINEERING FY
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Electrical",
                ClassName = "FY",
                Batch = "A1",
                Subject = "BASIC SCIENCE PHYSICS",
                Teacher = "PROF. A.S. KAPALE",
                Room = "304",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Electrical",
                ClassName = "FY",
                Batch = "A2",
                Subject = "BASIC SCIENCE CHEMISTRY",
                Teacher = "PROF. A.A.BHOMBE",
                Room = "316",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Electrical",
                ClassName = "FY",
                Batch = "All",
                Subject = "BASIC SCIENCE CHEMISTRY	",
                Teacher = "PROF. A.A.BHOMBE",
                Room = "306",
                Type = "Lecture",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Electrical",
                ClassName = "FY",
                Batch = "All",
                Subject = "COMMUNICATION SKILLS (ENGLISH)",
                Teacher = "PROF. V. N. BHORDE",
                Room = "306",
                Type = "Lecture",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Electrical",
                ClassName = "FY",
                Batch = "A1",
                Subject = "BASIC MATHEMATICS",
                Teacher = "--",
                Room = "306 ",
                Type = "--",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Electrical",
                ClassName = "FY",
                Batch = "A2",
                Subject = "BASIC MATHEMATICS",
                Teacher = "PROF. S.S. LANDE",
                Room = "306 ",
                Type = "--",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            //TUESDAY ELECTRICAL ENGINEERING FY
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Electrical",
                ClassName = "FY",
                Batch = "All",
                Subject = "BASIC SCIENCE PHYSICS",
                Teacher = "PROF. A.S. KAPALE",
                Room = "306",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Electrical",
                ClassName = "FY",
                Batch = "All",
                Subject = "BASIC MATHEMATICS",
                Teacher = "PROF. S.S. LANDE",
                Room = "306 ",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Electrical",
                ClassName = "FY",
                Batch = "A1",
                Subject = "ENGINEERING GRAPHICS",
                Teacher = "PROF. A.M. LANDGE",
                Room = "-- ",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Electrical",
                ClassName = "FY",
                Batch = "A2",
                Subject = "FUNDAMENTALS OF ICT ",
                Teacher = "PROF. B.F. SHAIKH",
                Room = "EX-13",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });

            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Electrical",
                ClassName = "FY",
                Batch = "A1",
                Subject = "ENGINEERING WORKSHOP PRACTICES ",
                Teacher = "PROF.Y.S.DESHMUKH",
                Room = "EX-2-02",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Electrical",
                ClassName = "FY",
                Batch = "A2",
                Subject = "ENGINEERING GRAPHICS ",
                Teacher = "PROF. A.M. LANDGE",
                Room = "--",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            //WEDNESDAY ELECTRICAL ENGINEERING FY
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Electrical",
                ClassName = "FY",
                Batch = "A1",
                Subject = "FUNDAMENTALS OF ICT ",
                Teacher = "PROF. B.F. SHAIKH",
                Room = "340",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Electrical",
                ClassName = "FY",
                Batch = "A2",
                Subject = "COMMUNICATION SKILLS (ENGLISH)",
                Teacher = "PROF. V. N. BHORDE",
                Room = "338",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Electrical",
                ClassName = "FY",
                Batch = "All",
                Subject = "BASIC MATHEMATICS",
                Teacher = "PROF. S.S. LANDE",
                Room = "306 ",
                Type = "Lecture",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Electrical",
                ClassName = "FY",
                Batch = "All",
                Subject = "COMMUNICATION SKILLS (ENGLISH)",
                Teacher = "PROF. V. N. BHORDE",
                Room = "306",
                Type = "Lecture",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Electrical",
                ClassName = "FY",
                Batch = "All",
                Subject = "BASIC MATHEMATICS",
                Teacher = "PROF. S.S. LANDE",
                Room = "306 ",
                Type = "Lecture",
                StartTime = "13:15",
                EndTime = "14:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Electrical",
                ClassName = "FY",
                Batch = "All",
                Subject = "FUNDAMENTALS OF ICT ",
                Teacher = "PROF. B.F. SHAIKH",
                Room = "307",
                Type = "Lecture",
                StartTime = "14:15",
                EndTime = "15:15"
            });
            //THURESDAY ELECTRICAL ENGINEERING FY
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Electrical",
                ClassName = "FY",
                Batch = "A1",
                Subject = "ENGINEERING GRAPHICS",
                Teacher = "PROF. A.M. LANDGE",
                Room = "--",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Electrical",
                ClassName = "FY",
                Batch = "A2",
                Subject = "ENGINEERING WORKSHOP PRACTICES ",
                Teacher = "PROF. S.S.GADHE",
                Room = "EX-2-02",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Electrical",
                ClassName = "FY",
                Batch = "A1",
                Subject = "BASIC SCIENCE PHYSICS",
                Teacher = "PROF. A.S. KAPALE",
                Room = "304",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Electrical",
                ClassName = "FY",
                Batch = "A2",
                Subject = "BASIC SCIENCE CHEMISTRY",
                Teacher = "PROF. A.A.BHOMBE",
                Room = "306",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Electrical",
                ClassName = "FY",
                Batch = "All",
                Subject = "COMMUNICATION SKILLS (ENGLISH)",
                Teacher = "PROF. V. N. BHORDE",
                Room = "306",
                Type = "Lecture",
                StartTime = "13:15",
                EndTime = "14:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Electrical",
                ClassName = "FY",
                Batch = "All",
                Subject = "ENGINEERING GRAPHICS",
                Teacher = "PROF. A.M. LANDGE",
                Room = "306",
                Type = "Lecture",
                StartTime = "14:15",
                EndTime = "15:15"
            });
            //FRIDAY ELECTRICAL ENGINEERING FY
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Electrical",
                ClassName = "FY",
                Batch = "All",
                Subject = "BASIC MATHEMATICS",
                Teacher = "PROF. S.S. LANDE",
                Room = "306 ",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Electrical",
                ClassName = "FY",
                Batch = "All",
                Subject = "ENGINEERING GRAPHICS",
                Teacher = "PROF. A.M. LANDGE",
                Room = "306",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Electrical",
                ClassName = "FY",
                Batch = "A1",
                Subject = "ENGINEERING WORKSHOP PRACTICES ",
                Teacher = "PROF.Y.S.DESHMUKH",
                Room = "EX-2-02",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Electrical",
                ClassName = "FY",
                Batch = "A2",
                Subject = "ENGINEERING GRAPHICS",
                Teacher = "PROF. A.M. LANDGE",
                Room = "---",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Electrical",
                ClassName = "FY",
                Batch = "All",
                Subject = "BASIC SCIENCE CHEMISTRY	",
                Teacher = "PROF. A.A.BHOMBE",
                Room = "306",
                Type = "Lecture",
                StartTime = "13:15",
                EndTime = "14:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Electrical",
                ClassName = "FY",
                Batch = "All",
                Subject = "BASIC MATHEMATICS",
                Teacher = "PROF. S.S. LANDE",
                Room = "306 ",
                Type = "Lecture",
                StartTime = "14:15",
                EndTime = "15:15"
            });
            //SATURDAY ELECTRICAL ENGINEERING FY
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Electrical",
                ClassName = "FY",
                Batch = "All",
                Subject = "YOGA AND MEDITATION",
                Teacher = "PROF. S.T. SHINGARE",
                Room = "306",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Electrical",
                ClassName = "FY",
                Batch = "All",
                Subject = "BASIC SCIENCE PHYSICS",
                Teacher = "PROF. A.S. KAPALE",
                Room = "304",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });

            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Electrical",
                ClassName = "FY",
                Batch = "A1",
                Subject = "COMMUNICATION SKILLS (ENGLISH)",
                Teacher = "PROF. V. N. BHORDE",
                Room = "338",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Electrical",
                ClassName = "FY",
                Batch = "A2",
                Subject = "ENGINEERING WORKSHOP PRACTICES ",
                Teacher = "PROF. S.S.GADHE",
                Room = "EX-2-02",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Electrical",
                ClassName = "FY",
                Batch = "A1",
                Subject = "TG ",
                Teacher = "PROF. S.S. LANDE",
                Room = "--",
                Type = "--",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Electrical",
                ClassName = "FY",
                Batch = "A2",
                Subject = "TG ",
                Teacher = "PROF.Y.S.DESHMUKH",
                Room = "--",
                Type = "--",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            //MONDAY ELECTRICAL ENGINEERING SY
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "All",
                Subject = "ELECTRICAL MATERIAL AND WIRING PRACTICE",
                Teacher = "PROF. S.S.GADHEE",
                Room = "306 ",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "All",
                Subject = "ELECTRICAL POWER GENERATION, TRANSMISSION AND DISTRIBUTION",
                Teacher = "PROF. Y.S.DESHMUKH",
                Room = "306 ",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "All",
                Subject = "ESSENCE OF INDIAN CONSTITUTION",
                Teacher = "PROF. S.A. NETKE",
                Room = "307",
                Type = "Lecture",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "All",
                Subject = "FUNDAMENTALS OF POWER ELECTRONICS",
                Teacher = "PROF. M. B. CHAVAN",
                Room = "307",
                Type = "Lecture",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "B1",
                Subject = "ELECTRICAL CIRCUITS AND NETWORK",
                Teacher = "PROF. S.A. NETKE",
                Room = "309",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "B2",
                Subject = "ELECTRICAL MATERIAL AND WIRING PRACTICE",
                Teacher = "PROF. S.S.GADHE",
                Room = "311",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "B3",
                Subject = "ELECTRICAL AND ELECTRONIC MEASUREMENT ",
                Teacher = "PROF. S.T.SHINGARE",
                Room = "308",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            //TUESDAY ELECTRICAL ENGINEERING SY
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "All",
                Subject = "ELECTRICAL AND ELECTRONIC MEASUREMENT ",
                Teacher = "PROF. S.T.SHINGARE",
                Room = "306",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "All",
                Subject = "ELECTRICAL CIRCUITS AND NETWORK",
                Teacher = "PROF. S.A. NETKE",
                Room = "306",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "All",
                Subject = "ELECTRICAL POWER GENERATION, TRANSMISSION AND DISTRIBUTION",
                Teacher = "PROF. Y.S.DESHMUKH",
                Room = "306 ",
                Type = "Lecture",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "All",
                Subject = "FUNDAMENTALS OF POWER ELECTRONICS",
                Teacher = "PROF. M. B. CHAVAN",
                Room = "306",
                Type = "Lecture",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "B1",
                Subject = "ELECTRICAL AND ELECTRONIC MEASUREMENT ",
                Teacher = "PROF. S.T.SHINGARE",
                Room = "308",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "B2",
                Subject = "ELECTRICAL CIRCUITS AND NETWORK",
                Teacher = "PROF. S.A. NETKE",
                Room = "309",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "B3",
                Subject = "ELECTRICAL MATERIAL AND WIRING PRACTICE",
                Teacher = "PROF. S.S.GADHE",
                Room = "311",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            //WEDNESDAY ELECTRICAL ENGINEERING SY
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "B1",
                Subject = "ELECTRICAL CIRCUITS AND NETWORK",
                Teacher = "PROF. S.A. NETKE",
                Room = "306",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "All",
                Subject = "ELECTRICAL AND ELECTRONIC MEASUREMENT ",
                Teacher = "PROF. S.T.SHINGARE",
                Room = "306",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });

            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "B1",
                Subject = "ELECTRICAL AND ELECTRONIC MEASUREMENT ",
                Teacher = "PROF. S.T.SHINGARE",
                Room = "308",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "B2",
                Subject = "ELECTRICAL MATERIAL AND WIRING PRACTICE",
                Teacher = "PROF. S.S.GADHE",
                Room = "311",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "B3",
                Subject = "FUNDAMENTALS OF POWER ELECTRONICS",
                Teacher = "PROF. M. B. CHAVAN",
                Room = "330",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "B1",
                Subject = "ELECTRICAL MATERIAL AND WIRING PRACTICE",
                Teacher = "PROF. S.S.GADHE",
                Room = "308",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "B2",
                Subject = "FUNDAMENTALS OF POWER ELECTRONICS",
                Teacher = "PROF. M. B. CHAVAN",
                Room = "330",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "B3",
                Subject = "ELECTRICAL POWER GENERATION, TRANSMISSION AND DISTRIBUTION",
                Teacher = "PROF. Y.S.DESHMUKH",
                Room = "311 ",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            //THURSDAY ELECTRICAL ENGINEERING SY
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "All",
                Subject = "ELECTRICAL POWER GENERATION, TRANSMISSION AND DISTRIBUTION",
                Teacher = "PROF. Y.S.DESHMUKH",
                Room = "306 ",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "All",
                Subject = "ELECTRICAL CIRCUITS AND NETWORK",
                Teacher = "PROF. S.A. NETKE",
                Room = "306",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "B1",
                Subject = "ELECTRICAL POWER GENERATION, TRANSMISSION AND DISTRIBUTION",
                Teacher = "PROF. Y.S.DESHMUKH",
                Room = "311 ",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "B2",
                Subject = "FUNDAMENTALS OF POWER ELECTRONICS",
                Teacher = "PROF. M. B. CHAVAN",
                Room = "330",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });

            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "B3",
                Subject = "ELECTRICAL CIRCUITS AND NETWORK",
                Teacher = "PROF. S.A. NETKE",
                Room = "309",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "B1",
                Subject = "ELECTRICAL CIRCUITS AND NETWORK",
                Teacher = "PROF. S.A. NETKE",
                Room = "309",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "B2",
                Subject = "ELECTRICAL AND ELECTRONIC MEASUREMENT ",
                Teacher = "PROF. S.T.SHINGARE",
                Room = "311",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "B3",
                Subject = "FUNDAMENTALS OF POWER ELECTRONICS",
                Teacher = "PROF. M. B. CHAVAN",
                Room = "330",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            //FRIDAY ELECTRICAL ENGINEERING SY
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "B1",
                Subject = "FUNDAMENTALS OF POWER ELECTRONICS",
                Teacher = "PROF. M. B. CHAVAN",
                Room = "330",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "B2",
                Subject = "ELECTRICAL AND ELECTRONIC MEASUREMENT ",
                Teacher = "PROF. S.T.SHINGARE",
                Room = "308",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "B3",
                Subject = "ELECTRICAL MATERIAL AND WIRING PRACTICE",
                Teacher = "PROF. S.S.GADHE",
                Room = "308",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "All",
                Subject = "FUNDAMENTALS OF POWER ELECTRONICS",
                Teacher = "PROF. M. B. CHAVAN",
                Room = "306",
                Type = "Lecture",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "All",
                Subject = "ELECTRICAL AND ELECTRONIC MEASUREMENT ",
                Teacher = "PROF. S.T.SHINGARE",
                Room = "306",
                Type = "Lecture",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "B1",
                Subject = "FUNDAMENTALS OF POWER ELECTRONICS",
                Teacher = "PROF. M. B. CHAVAN",
                Room = "330",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "B2",
                Subject = "ELECTRICAL CIRCUITS AND NETWORK",
                Teacher = "PROF. S.A. NETKE",
                Room = "309",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "B3",
                Subject = "ELECTRICAL AND ELECTRONIC MEASUREMENT ",
                Teacher = "PROF. S.T.SHINGARE",
                Room = "311",
                Type = "Practical",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            //Saturday ELECTRICAL ENGINEERING SY
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "B1",
                Subject = "ELECTRICAL MATERIAL AND WIRING PRACTICE",
                Teacher = "PROF. S.S.GADHE",
                Room = "308",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "B2",
                Subject = "ELECTRICAL POWER GENERATION, TRANSMISSION AND DISTRIBUTION",
                Teacher = "PROF. Y.S.DESHMUKH",
                Room = "308 ",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });

            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "B3",
                Subject = "ELECTRICAL CIRCUITS AND NETWORK",
                Teacher = "PROF. S.A. NETKE",
                Room = "309",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "All",
                Subject = "ELECTRICAL CIRCUITS AND NETWORK",
                Teacher = "PROF. S.A. NETKE",
                Room = "306",
                Type = "Lecture",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "All",
                Subject = "ELECTRICAL POWER GENRATION,TRANSMISSION AND DISTRIBUTION",
                Teacher = "PROF. Y.S.DESHMUKH",
                Room = "306",
                Type = "Lecture",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "ELECTRICAL",
                ClassName = "SY",
                Batch = "All",
                Subject = "ELECTRICAL POWER GENERATION, TRANSMISSION AND DISTRIBUTION",
                Teacher = "PROF. Y.S.DESHMUKH",
                Room = "306 ",
                Type = "Lecture",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "B1",
                Subject = "TG ",
                Teacher = "PROF. S.S.GADHE",
                Room = "--",
                Type = "--",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "B2",
                Subject = "TG ",
                Teacher = "PROF. M. B. CHAVAN",
                Room = "--",
                Type = "--",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Electrical",
                ClassName = "SY",
                Batch = "B3",
                Subject = "TG ",
                Teacher = "PROF. S.T.SHINGARE",
                Room = "--",
                Type = "--",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            //MONDAY ELECTRICAL ENGINEERING TY
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "All",
                Subject = "RENEWABLE ENERGY CONSERVATION",
                Teacher = "PROF. B.F. SHAIKH",
                Room = "307 ",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "All",
                Subject = "INDUSTRIAL AC MACHINES",
                Teacher = "PROF. V.S. SOLANKE",
                Room = "307 ",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "C1",
                Subject = "INDUSTRIAL AC MACHINES",
                Teacher = "PROF. V.S. SOLANKE",
                Room = "309",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "C2",
                Subject = "ENTREPRENEURSHIP DEVELOPMENT",
                Teacher = "PROF.Y.S.DESHMUKH",
                Room = "311 ",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "C3",
                Subject = "RENEWABLE ENERGY CONSERVATION",
                Teacher = "PROF. B.F. SHAIKH",
                Room = "308 ",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "All",
                Subject = "RENEWABLE ENERGY CONSERVATION",
                Teacher = "PROF. B.F. SHAIKH",
                Room = "307 ",
                Type = "Lecture",
                StartTime = "13:15",
                EndTime = "14:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Monday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "All",
                Subject = "SWITCHGEAR AND PROTECTION",
                Teacher = "PROF. S.H. PATALE",
                Room = "307 ",
                Type = "Lecture",
                StartTime = "14:15",
                EndTime = "15:15"
            });

            //Tuesday ELECTRICAL ENGINEERING TY
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "C1",
                Subject = "SWITCHGEAR AND PROTECTION",
                Teacher = "PROF. S.H. PATALE",
                Room = "311 ",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "C2",
                Subject = "RENEWABLE ENERGY CONSERVATION",
                Teacher = "PROF. B.F. SHAIKH",
                Room = "308 ",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "C3",
                Subject = "ENTREPRENEURSHIP DEVELOPMENT",
                Teacher = "PROF.Y.S.DESHMUKH",
                Room = "311 ",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "All",
                Subject = "INDUSTRIAL AC MACHINES",
                Teacher = "PROF. V.S. SOLANKE",
                Room = "307 ",
                Type = "Lecture",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "All",
                Subject = "SWITCHGEAR AND PROTECTION",
                Teacher = "PROF. S.H. PATALE",
                Room = "307 ",
                Type = "Lecture",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "All",
                Subject = "INDUSTRIAL AC MACHINES",
                Teacher = "PROF. V.S. SOLANKE",
                Room = "307 ",
                Type = "Lecture",
                StartTime = "13:15",
                EndTime = "14:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Tuesday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "All",
                Subject = "SWITCHGEAR AND PROTECTION",
                Teacher = "PROF. S.H. PATALE",
                Room = "307 ",
                Type = "Lecture",
                StartTime = "14:15",
                EndTime = "15:15"
            });
            //WEDNESDAY ELECTRICAL ENGINEERING TY
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "C1",
                Subject = "ENTREPRENEURSHIP DEVELOPMENT",
                Teacher = "PROF.Y.S.DESHMUKH",
                Room = "308 ",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "C2",
                Subject = "SWITCHGEAR AND PROTECTION",
                Teacher = "PROF. S.H. PATALE",
                Room = "311 ",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "C3",
                Subject = "INDUSTRIAL AC MACHINES",
                Teacher = "PROF. V.S. SOLANKE",
                Room = "309 ",
                Type = "Practical",
                StartTime = "08:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "All",
                Subject = "RENEWABLE ENERGY CONSERVATION",
                Teacher = "PROF. B.F. SHAIKH",
                Room = "307 ",
                Type = "Lecture",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "All",
                Subject = "ENTREPRENEURSHIP DEVELOPMENT",
                Teacher = "PROF.Y.S.DESHMUKH",
                Room = "307 ",
                Type = "Lecture",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "All",
                Subject = "SWITCHGEAR AND PROTECTION",
                Teacher = "PROF. S.H. PATALE",
                Room = "307",
                Type = "Lecture",
                StartTime = "13:15",
                EndTime = "14:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Wednesday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "All",
                Subject = "INDUSTRIAL AC MACHINES",
                Teacher = "PROF. V.S. SOLANKE",
                Room = "306 ",
                Type = "Lecture",
                StartTime = "14:15",
                EndTime = "15:15"
            });

            //THURSDAY ELECTRICAL ENGINEERING TY
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "All",
                Subject = "RENEWABLE ENERGY CONSERVATION",
                Teacher = "PROF. B.F. SHAIKH",
                Room = "307 ",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "All",
                Subject = "INDUSTRIAL AC MACHINES",
                Teacher = "PROF. V.S. SOLANKE",
                Room = "307 ",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "All",
                Subject = "RENEWABLE ENERGY CONSERVATION",
                Teacher = "PROF. B.F. SHAIKH",
                Room = "307 ",
                Type = "Lecture",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "All",
                Subject = "SWITCHGEAR AND PROTECTION",
                Teacher = "PROF. S.H. PATALE",
                Room = "307 ",
                Type = "Lecture",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "All",
                Subject = "INDUSTRIAL AC MACHINES",
                Teacher = "PROF. V.S. SOLANKE",
                Room = "307 ",
                Type = "Lecture",
                StartTime = "13:15",
                EndTime = "14:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Thursday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "All",
                Subject = "SWITCHGEAR AND PROTECTION",
                Teacher = "PROF. S.H. PATALE",
                Room = "307 ",
                Type = "Lecture",
                StartTime = "14:15",
                EndTime = "15:15"
            });

            //FRIDAY ELECTRICAL ENGINEERING TY
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "All",
                Subject = "RENEWABLE ENERGY CONSERVATION",
                Teacher = "PROF. B.F. SHAIKH",
                Room = "307 ",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "All",
                Subject = "SWITCHGEAR AND PROTECTION",
                Teacher = "PROF. S.H. PATALE",
                Room = "307 ",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "C1",
                Subject = "RENEWABLE ENERGY CONSERVATION",
                Teacher = "PROF. B.F. SHAIKH",
                Room = "308 ",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "C3",
                Subject = "INDUSTRIAL AC MACHINES",
                Teacher = "PROF. V.S. SOLANKE",
                Room = "309 ",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "C1",
                Subject = "SWITCHGEAR AND PROTECTION",
                Teacher = "PROF. S.H. PATALE",
                Room = "311 ",
                Type = "Practical",
                StartTime = "11:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "All",
                Subject = "ENTREPRENEURSHIP DEVELOPMENT",
                Teacher = "PROF.Y.S.DESHMUKH",
                Room = "307 ",
                Type = "Lecture",
                StartTime = "13:15",
                EndTime = "14:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Friday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "All",
                Subject = "SEMINAR AND PROJECT INITIATION COURSE",
                Teacher = "PROF. S.H. PATALE",
                Room = "307 ",
                Type = "Lecture",
                StartTime = "14:15",
                EndTime = "15:15"
            });

            //SATARDAY ELECTRICAL ENGINEERING TY
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "All",
                Subject = "RENEWABLE ENERGY CONSERVATION",
                Teacher = "PROF. B.F. SHAIKH",
                Room = "307 ",
                Type = "Lecture",
                StartTime = "08:15",
                EndTime = "09:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "All",
                Subject = "SWITCHGEAR AND PROTECTION",
                Teacher = "PROF. S.H. PATALE",
                Room = "307 ",
                Type = "Lecture",
                StartTime = "09:15",
                EndTime = "10:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "All",
                Subject = "ENTREPRENEURSHIP DEVELOPMENT",
                Teacher = "PROF.Y.S.DESHMUKH",
                Room = "307 ",
                Type = "Lecture",
                StartTime = "11:00",
                EndTime = "12:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "All",
                Subject = "INDUSTRIAL AC MACHINES",
                Teacher = "PROF. V.S. SOLANKE",
                Room = "307 ",
                Type = "Lecture",
                StartTime = "12:00",
                EndTime = "13:00"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "c1",
                Subject = "TG ",
                Teacher = "PROF. B.F. SHAIKH",
                Room = "--",
                Type = "--",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "C2",
                Subject = "TG ",
                Teacher = "PROF. S.A. NETKE",
                Room = "--",
                Type = "--",
                StartTime = "13:15",
                EndTime = "15:15"
            });
            timetableData.Add(new Timetable
            {
                Day = "Saturday",
                Department = "Electrical",
                ClassName = "TY",
                Batch = "C2",
                Subject = "TG ",
                Teacher = "PROF. V.S. SOLANKE",
                Room = "--",
                Type = "--",
                StartTime = "13:15",
                EndTime = "15:15"
            });
        }

        private string GetStatus(Timetable item)
        {
            DateTime now = DateTime.Now;

            DateTime start =
                DateTime.Parse(DateTime.Today.ToString("yyyy-MM-dd") +
                " " + item.StartTime);

            DateTime end =
                DateTime.Parse(DateTime.Today.ToString("yyyy-MM-dd") +
                " " + item.EndTime);

            if (now >= start && now <= end)
                return "Running";

            if (now < start)
                return "Not Started";

            return "Completed";
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "Total Records = " + timetableData.Count;
            phLectures.Controls.Clear();

            string selectedDay = ddlDay.SelectedValue;

            var result = timetableData.Where(x =>
             x.Day == selectedDay &&
             x.Department == ddlDepartment.SelectedValue &&
             x.ClassName == ddlClass.SelectedValue
         ).ToList();

            if (result.Count == 0)
            {
                lblMessage.Text = "No Timetable Found";
                return;
            }

            lblMessage.Text =
               lblMessage.Text =
                "Day=" + ddlDay.SelectedValue +
                " Dept=" + ddlDepartment.SelectedValue +
                " Class=" + ddlClass.SelectedValue +
                " Time=" + DateTime.Now.ToString("HH:mm");

            foreach (var item in result)
            {
                string status = GetStatus(item);

                string typeColor =
                    item.Type == "Lecture" ? "green" : "red";

                string statusColor = "gray";

                if (status == "Running")
                    statusColor = "green";
                else if (status == "Not Started")
                    statusColor = "orange";
                else
                    statusColor = "red";

                phLectures.Controls.Add(new Literal
                {
                    Text = $@"
            <tr>
                <td>{item.ClassName}</td>

                <td style='color:{statusColor};
                           font-weight:bold'>
                    {status}
                </td>

                <td>{item.Batch}</td>

                <td>{item.Subject}</td>

                <td style='color:{typeColor};
                           font-weight:bold'>
                    {item.Type}
                </td>

                <td>{item.Teacher}</td>

                <td>{item.StartTime} -
                    {item.EndTime}</td>

                <td>{item.Room}</td>
            </tr>"
                });
            }
        }

        protected void btnCurrentLecture_Click(object sender, EventArgs e)
        {
            phLectures.Controls.Clear();

            string selectedDay = DateTime.Now.DayOfWeek.ToString();
            DateTime now = DateTime.Now;

            var result = timetableData.Where(x =>
            {
                DateTime start =
                    DateTime.Today.Add(TimeSpan.Parse(x.StartTime));

                DateTime end =
                    DateTime.Today.Add(TimeSpan.Parse(x.EndTime));

                return x.Day == selectedDay &&
                       x.Department == ddlDepartment.SelectedValue &&
                       x.ClassName == ddlClass.SelectedValue &&
                       now >= start &&
                       now <= end;
            }).ToList();

            if (result.Count == 0)
            {
                lblMessage.Text =
                "Current Time: " + DateTime.Now.ToString("HH:mm");
                return;
            }

            lblMessage.Text =
                "Current Running Lecture / Practical";

            foreach (var item in result)
            {
                phLectures.Controls.Add(new Literal
                {
                    Text = $@"
            <tr>
                <td>{item.ClassName}</td>
                <td style='color:green;font-weight:bold'>
                    Running
                </td>
                <td>{item.Batch}</td>
                <td>{item.Subject}</td>
                <td>{item.Type}</td>
                <td>{item.Teacher}</td>
                <td>{item.StartTime} - {item.EndTime}</td>
                <td>{item.Room}</td>
            </tr>"
                });
            }
        }
    }
}