using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace TaxiOrder.Models
{
    public class Employee
    {
        [Key]
        public Guid Id { get; set; }

        public Guid user_Id_FK { get; set; }
        [ForeignKey(nameof(user_Id_FK))]
        public User User { get; set; }

        [Required(ErrorMessage = "Поле Фамилия не заполнено.")]
        [StringLength(50, ErrorMessage = "Длина фамилии не может превышать 100 символов.")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Поле Имя не заполнено.")]
        [StringLength(50, ErrorMessage = "Длина имени не может превышать 100 символов.")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Поле Отчество не заполнено.")]
        [StringLength(50, ErrorMessage = "Длина отчества не может превышать 100 символов.")]
        public string Patronymic { get; set; }

        [Required(ErrorMessage = "Поле Номер телефона не заполнено.")]
        [Phone]
        public string PhoneNumber { get; set; }

        public string ExtensionNum { get; set; }

        [Required(ErrorMessage = "Поле Дата рождения не заполнено.")]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Поле Отдел не заполнено.")]
        public int DivisionFK { get; set; }
        [ForeignKey(nameof(DivisionFK))]
        public Division Division { get; set; }

        [Required(ErrorMessage = "Поле Должность не заполнено.")]
        public int PositionFK { get; set; }
        [ForeignKey(nameof(PositionFK))]
        public Position Position { get; set; }

        public DateTime Date { get; set; }
        public ICollection<Order> Order { get; set; }

        public string Login { get; set; }



        [NotMapped]
        public string FullName
        {
            get
            {
                string fName = $"{LastName} {FirstName} {Patronymic}";
                return fName;
            }
        }

        [NotMapped]
        public int Age
        {
            get
            {
                DateTime dateNow = DateTime.Now;
                int age = dateNow.Year - DateOfBirth.Year;
                if (dateNow.Month < DateOfBirth.Month ||
                    (dateNow.Month == DateOfBirth.Month && dateNow.Day < DateOfBirth.Day)) age--;
                return (age);
            }
        }
    }
}
