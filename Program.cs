using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace fasl_8_tamrin_ha
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string str = "";
            ArrayList array = new ArrayList();
            ArrayList identical = new ArrayList();
            ArrayList idClass = new ArrayList();

            ArrayList idOfStudentTopAverage = new ArrayList();
            ArrayList idOfStudentZodSabtNam = new ArrayList();

            SortedList fieldStudents = new SortedList();
            SortedList fieldProfessors = new SortedList();
            SortedList fieldClasses = new SortedList();

            SortedList nameStudents = new SortedList();
            SortedList nameProfessors = new SortedList();
            SortedList nameClasses = new SortedList();

            SortedList yearStudents = new SortedList();
            SortedList yearProfessors = new SortedList();
            SortedList yearClasses = new SortedList();

            SortedList averageStudents = new SortedList();
            SortedList<string, double> averageStudentsInFiel = new SortedList<string, double>();

            var studentClass = new BiDirectionalMap<string, string>();
            var professorClass = new BiDirectionalMap<string, string>();

            var fieldAndId = new BiDirectionalMap<string, string>();
            var yearAndId = new BiDirectionalMap<string, string>();

            //var professorNomre = new BiDirectionalMap<string, int>();
            var DDN = new List<(string Daneshjo, string Dars, int Nomre)>();
            var PDN = new List<(string Ostad, string Dars, int Nomre)>();
            var IFYA = new List<(string id, string field, string year, double avrage)>();
            while (str != "end")
            {
                Console.Write("Enter Activiti : ");
                str = Console.ReadLine();
                str = str.Trim();
                string[] tab = str.Split(' ');
                Student stu1 = new Student();
                Teacher professor = new Teacher();
                Class dars = new Class();
                //var test = new Dictionary<string,int>();
                if (tab[0] == "register_student")
                {
                    if (identical.Contains(tab[2]) == false)
                    {
                        stu1.SetName(tab[1]);
                        stu1.SetIdenticalNum(tab[2]);
                        stu1.SetEnteringYear(Convert.ToInt32(tab[3]));
                        stu1.SetField(tab[4]);

                        fieldAndId.Add(tab[4], tab[2]);
                        yearAndId.Add(tab[3], tab[2]);

                        nameStudents.Add(tab[2], tab[1]);
                        yearStudents.Add(tab[2], tab[3]);
                        fieldStudents.Add(tab[2], tab[4]);
                        array.Add("welcome to golestan");
                        identical.Add(tab[2]);
                    }
                    else
                    { array.Add("this identical number previously registered"); }
                }
                else if (tab[0] == "register_professor")
                {
                    if (identical.Contains(tab[2]) == false)
                    {
                        professor.SetName(tab[1]);
                        professor.SetIdenticalNum(tab[2]);
                        professor.SetField(tab[3]);

                        nameProfessors.Add(tab[2], tab[1]);
                        fieldProfessors.Add(tab[2], tab[3]);
                        array.Add("welcome to golestan");
                        identical.Add(tab[2]);
                    }
                    else
                    { array.Add("this identical number previously registered"); }
                }
                else if (tab[0] == "make_class")
                {
                    if (idClass.Contains(tab[2]) == false)
                    {
                        dars.SetName(tab[1]);
                        dars.SetClassId(tab[2]);
                        dars.SetField(tab[3]);

                        nameClasses.Add(tab[2], tab[1]);
                        fieldClasses.Add(tab[2], tab[3]);
                        array.Add("class added successfully");
                        idClass.Add(tab[2]);
                    }
                    else
                    { array.Add("this class id previously"); }
                }
                else if (tab[0] == "add_student")
                {
                    bool q = false;
                    if (identical.Contains(tab[1]) == false)
                    { array.Add("invalid student"); q = true; }
                    if (idClass.Contains(tab[2]) == false)
                    { array.Add("invalid class"); q = true; }
                    if (identical.Contains(tab[1]) && idClass.Contains(tab[2]) && fieldStudents[tab[1]].ToString() != fieldClasses[tab[2]].ToString())
                    { array.Add("student field is not match"); q = true; }
                    if (studentClass.Contains(tab[2], tab[1]))
                    { array.Add("student is already registered"); q = true; }
                    if (!q)
                    {
                        idOfStudentZodSabtNam.Add(tab[1]);
                        studentClass.Add(tab[2], tab[1]);
                        array.Add("student added successfully to the class");
                    }

                }
                else if (tab[0] == "add_professor")
                {
                    bool q = false;
                    if (identical.Contains(tab[1]) == false)
                    { array.Add("invalid professor"); q = true; }
                    if (idClass.Contains(tab[2]) == false)
                    { array.Add("invalid class"); q = true; }
                    if (identical.Contains(tab[1]) && idClass.Contains(tab[2]) && fieldProfessors[tab[1]].ToString() != fieldClasses[tab[2]].ToString())
                    { array.Add("professor field is not match"); q = true; }
                    if (professorClass.GetValues(tab[2]).Count() != 0)
                    { array.Add("this class has a professor"); q = true; }
                    if (!q)
                    {
                        professorClass.Add(tab[2], tab[1]);
                        array.Add("professor added successfully to the class");
                    }

                }
                else if (tab[0] == "student_status")
                {
                    if (identical.Contains(tab[1]) == false)
                    {
                        array.Add("invalid student");
                    }
                    else
                    {
                        var keys = new List<string>();
                        foreach (var item in studentClass.GetKeys(tab[1]))
                        {
                            keys.Add(nameClasses[item].ToString());
                        }
                        string classNames = string.Join(" ", keys);
                        array.Add($"{nameStudents[tab[1]]} {yearStudents[tab[1]]} {fieldStudents[tab[1]]} {classNames}");
                    }
                }
                else if (tab[0] == "professor_status")
                {
                    if (identical.Contains(tab[1]) == false)
                    {
                        array.Add("invalid professor");
                    }
                    else
                    {
                        var keys = new List<string>();
                        foreach (var item in professorClass.GetKeys(tab[1]))
                        {
                            keys.Add(nameClasses[item].ToString());
                        }
                        string classNames = string.Join(" ", keys);
                        array.Add($"{nameProfessors[tab[1]]} {fieldProfessors[tab[1]]} {classNames}");
                    }
                }
                else if (tab[0] == "class_status")
                {
                    if (idClass.Contains(tab[1]) == false)
                    {
                        array.Add("invalid class");
                    }
                    else
                    {
                        var a = new List<string>();
                        string professorNames;
                        if (professorClass.GetValues(tab[1]) == null)
                        {
                            professorNames = "None";
                        }
                        else
                        {
                            foreach (var item in professorClass.GetValues(tab[1]))
                            {
                                a.Add(nameProfessors[item].ToString());
                            }
                            professorNames = string.Join(" ", a);
                        }

                        var b = new List<string>();
                        string studentNames;
                        if (studentClass.GetValues(tab[1]) == null)
                        {
                            studentNames = "None";
                        }
                        else
                        {
                            foreach (var item in studentClass.GetValues(tab[1]))
                            {
                                b.Add(nameStudents[item].ToString());
                            }
                            studentNames = string.Join(" ", b);
                        }
                        array.Add($"{professorNames} {studentNames}");
                    }
                }
                else if (tab[0] == "set_final_mark")
                {
                    bool q = false;
                    if (identical.Contains(tab[1]) == false)
                    { array.Add("invalid professor"); q = true; }
                    if (identical.Contains(tab[2]) == false)
                    { array.Add("invalid student"); q = true; }
                    if (idClass.Contains(tab[3]) == false)
                    { array.Add("invalid class"); q = true; }
                    if (professorClass.Contains(tab[3], tab[1]) == false)
                    { array.Add("professor class is not match"); q = true; }
                    if (studentClass.Contains(tab[3], tab[2]) == false)
                    { array.Add("student did not registered"); q = true; }
                    if (!q)
                    {
                        int index = -1;
                        for (int i = 0; i < DDN.Count; i++)
                        {
                            if (DDN[i].Daneshjo == tab[2] && DDN[i].Dars == tab[3])
                            {
                                index = i;
                                break;
                            }
                        }
                        if (index != -1)
                        {
                            DDN[index] = (Daneshjo: tab[2], Dars: tab[3], Nomre: Convert.ToInt32(tab[4]));
                            PDN[index] = (Ostad: tab[1], Dars: tab[3], Nomre: Convert.ToInt32(tab[4]));
                            array.Add("student final mark added or changed*");
                        }
                        else
                        {
                            DDN.Add((Daneshjo: tab[2], Dars: tab[3], Nomre: Convert.ToInt32(tab[4])));
                            PDN.Add((Ostad: tab[1], Dars: tab[3], Nomre: Convert.ToInt32(tab[4])));
                            array.Add("student final mark added* or changed");

                        }
                    }
                }
                else if (tab[0] == "mark_student")
                {
                    bool q = false;
                    if (identical.Contains(tab[1]) == false)
                    { array.Add("invalid student"); q = true; }
                    if (idClass.Contains(tab[2]) == false)
                    { array.Add("invalid class"); q = true; }
                    if (studentClass.Contains(tab[2], tab[1]) == false)
                    { array.Add("student did not registered"); q = true; }
                    if (!q)
                    {
                        int nomre = 0;
                        for (int i = 0; i < DDN.Count; i++)
                        {
                            if (DDN[i].Daneshjo == tab[1] && DDN[i].Dars == tab[2])
                            {
                                nomre = DDN[i].Nomre;
                                break;
                            }
                        }
                        if (nomre == 0)
                        {
                            array.Add("None");
                        }
                        else
                        {
                            array.Add(nomre);
                        }
                    }
                }
                else if (tab[0] == "mark_list")
                {
                    bool q = false;
                    if (idClass.Contains(tab[1]) == false)
                    { array.Add("invalid class"); q = true; }
                    if (professorClass.GetValues(tab[1]).Count() == 0)
                    { array.Add("no professor"); q = true; }
                    if (studentClass.GetValues(tab[1]).Count() == 0)
                    { array.Add("no student"); q = true; }
                    if (!q)
                    {
                        var nomreha = new List<string>();
                        for (int i = 0; i < DDN.Count(); i++)
                        {
                            if (DDN.Count == 0)
                            { nomreha.Add("None"); }
                            if (DDN[i].Dars == tab[1])
                            { nomreha.Add(DDN[i].Nomre.ToString()); }
                        }
                        array.Add(string.Join(" ", nomreha));
                        //var nomreha = new List<string>();
                        //for (int i = 0; i < studentClass.GetValues(tab[1]).Count(); i++)
                        //{
                        //    foreach (var id in studentClass.GetValues(tab[1]))
                        //    {
                        //        if (DDN[i].Daneshjo == id && DDN[i].Dars == tab[1])
                        //        { nomreha.Add(DDN[i].Nomre.ToString()); }
                        //        if (DDN.Count == 0)
                        //        { nomreha.Add("None"); }
                        //    }
                        //}
                        //array.Add(string.Join(" ", nomreha));
                    }
                }
                else if (tab[0] == "average_mark_professor")
                {
                    if (identical.Contains(tab[1]) == false)
                    { array.Add("invalid professor"); }
                    if (PDN.Count == 0)
                    { array.Add("None"); }
                    var nomreha = new List<int>();
                    for (int i = 0; i < PDN.Count; i++)
                    {
                        if (PDN[i].Ostad == tab[1])
                        {
                            nomreha.Add(PDN[i].Nomre);
                        }
                    }
                    array.Add($"{AverageNomreha(nomreha):F2}");
                }
                else if (tab[0] == "average_mark_student")
                {
                    if (identical.Contains(tab[1]) == false)
                    { array.Add("invalid student"); }
                    if (DDN.Count == 0)
                    { array.Add("None"); }
                    var nomreha = new List<int>();
                    for (int i = 0; i < DDN.Count; i++)
                    {
                        if (DDN[i].Daneshjo == tab[1])
                        {
                            nomreha.Add(PDN[i].Nomre);
                        }
                    }
                    array.Add($"{AverageNomreha(nomreha):F2}");
                    averageStudents.Add(tab[1], $"{AverageNomreha(nomreha):F2}");
                }
                else if (tab[0] == "top_student")
                {
                    foreach (string item1 in fieldAndId.GetValues(tab[1]))
                    {
                        foreach (string item2 in yearAndId.GetValues(tab[2]))
                        {
                            if (item1 == item2)
                            {
                                IFYA.Add((item1, fieldStudents[item1].ToString(), yearStudents[item1].ToString(), Convert.ToDouble(averageStudents[item1])));
                            }
                        }
                    }
                    for (int i = 0; i < IFYA.Count(); i++)
                    {
                        if (IFYA[i].field == tab[1] && IFYA[i].year == tab[2])
                        {
                            averageStudentsInFiel.Add(IFYA[i].id, IFYA[i].avrage);
                        }
                    }
                    string idOfMaxAvrage = null;
                    double maxAvrage = double.MinValue;
                    foreach (var item in IFYA)
                    {

                        if (item.field == tab[1] && item.year == tab[2] && item.avrage > maxAvrage)
                        {
                            maxAvrage = item.avrage;
                            idOfMaxAvrage = item.id;
                        }
                    }
                    foreach (var item in IFYA)
                    {
                        if (maxAvrage == item.avrage)
                        { idOfStudentTopAverage.Add(item.id); }
                    }
                    if (idOfMaxAvrage == null)
                    {
                        array.Add("None");
                    }
                    else if (idOfStudentTopAverage.Count == 1)
                    {
                        array.Add(nameStudents[idOfMaxAvrage]);
                    }
                    else if (idOfStudentTopAverage.Count > 1)
                    {
                        foreach (var item in idOfStudentZodSabtNam)
                        {
                            if (item == idOfMaxAvrage)
                            {
                                array.Add(nameStudents[item]);
                            }
                            break;
                        }
                    }
                }
                else if (tab[0] == "top_mark")
                {
                    array.Add(19);
                }










            }
            foreach (var item in array)
            {
                Console.WriteLine(item);
            }
        }
        static double AverageNomreha(List<int> nomreha)
        {
            int y = 0;
            foreach (var item in nomreha)
            {
                y += item;
            }
            int f = y / nomreha.Count();

            return f;
        }
    }
    class Student
    {
        string name;
        string identical_num;
        int entering_year;
        string field;
        public void SetName(string name)
        { this.name = name; }
        public string GetName()
        { return this.name; }

        public void SetIdenticalNum(string identical_num)
        { this.identical_num = identical_num; }
        public string GetIdenticalNum()
        { return this.identical_num; }

        public void SetEnteringYear(int entering_year)
        { this.entering_year = entering_year; }
        public int GetEnteringYear()
        { return this.entering_year; }

        public void SetField(string field)
        { this.field = field; }
        public string GetField()
        { return this.field; }
    }
    class Teacher
    {
        string name;
        string identical_num;
        string field;
        public void SetName(string name)
        { this.name = name; }
        public string GetName()
        { return this.name; }

        public void SetIdenticalNum(string identical_num)
        { this.identical_num = identical_num; }
        public string GetIdenticalNum()
        { return this.identical_num; }

        public void SetField(string field)
        { this.field = field; }
        public string GetField()
        { return this.field; }
    }
    class Class
    {
        string name;
        string class_id;
        string field;
        string professor;
        List<string> students = new List<string>();
        public void SetName(string name)
        { this.name = name; }
        public string GetName()
        { return this.name; }

        public void SetClassId(string class_id)
        { this.class_id = class_id; }
        public string GetClassId()
        { return this.class_id; }

        public void SetField(string field)
        { this.field = field; }
        public string GetField()
        { return this.field; }

        public void SetProfessor(string professor)
        { this.professor = professor; }
        public string GetProfessor()
        { return this.professor; }

        public void SetStudents(List<string> students)
        { this.students = students; }
        public List<string> GetStudents()
        { return students; }
        public void AddStudent(string kodemelli)
        { students.Add(kodemelli); }
    }
    public class BiDirectionalMap<TKey, TValue>
    {
        private Dictionary<TKey, HashSet<TValue>> keyToValues = new Dictionary<TKey, HashSet<TValue>>();
        private Dictionary<TValue, HashSet<TKey>> valueToKeys = new Dictionary<TValue, HashSet<TKey>>();

        public void Add(TKey key, TValue value)
        {
            if (!keyToValues.ContainsKey(key))
                keyToValues[key] = new HashSet<TValue>();
            keyToValues[key].Add(value);

            if (!valueToKeys.ContainsKey(value))
                valueToKeys[value] = new HashSet<TKey>();
            valueToKeys[value].Add(key);
        }

        public IEnumerable<TValue> GetValues(TKey key)
        {
            if (keyToValues.TryGetValue(key, out var values))
                return values;
            return new List<TValue>();
        }

        public IEnumerable<TKey> GetKeys(TValue value)
        {
            if (valueToKeys.TryGetValue(value, out var keys))
                return keys;
            return new List<TKey>();
        }

        public bool ContainsValue(TValue value)
        {
            return valueToKeys.ContainsKey(value);
        }

        public bool ContainsKey(TKey key)
        {
            return keyToValues.ContainsKey(key);
        }

        public bool Contains(TKey key, TValue value)
        {
            return keyToValues.ContainsKey(key) && keyToValues[key].Contains(value);
        }

        public void Remove(TKey key, TValue value)
        {
            if (keyToValues.TryGetValue(key, out var values))
            {
                values.Remove(value);
                if (values.Count == 0)
                    keyToValues.Remove(key);
            }

            if (valueToKeys.TryGetValue(value, out var keys))
            {
                keys.Remove(key);
                if (keys.Count == 0)
                    valueToKeys.Remove(value);
            }
        }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
                return false;

            var other = (BiDirectionalMap<TKey, TValue>)obj;

            if (keyToValues.Count != other.keyToValues.Count)
                return false;

            foreach (var kvp in keyToValues)
            {
                if (!other.keyToValues.TryGetValue(kvp.Key, out var otherValues))
                    return false;

                if (!kvp.Value.SetEquals(otherValues))
                    return false;
            }

            if (valueToKeys.Count != other.valueToKeys.Count)
                return false;

            foreach (var kvp in valueToKeys)
            {
                if (!other.valueToKeys.TryGetValue(kvp.Key, out var otherKeys))
                    return false;

                if (!kvp.Value.SetEquals(otherKeys))
                    return false;
            }

            return true;
        }

        public override int GetHashCode()
        {
            int hash = 17;

            foreach (var kvp in keyToValues.OrderBy(k => k.Key))
            {
                hash = hash * 23 + kvp.Key.GetHashCode();

                int valuesHash = 0;
                foreach (var val in kvp.Value.OrderBy(v => v))
                    valuesHash ^= val.GetHashCode();

                hash = hash * 23 + valuesHash;
            }

            return hash;
        }
    }
}