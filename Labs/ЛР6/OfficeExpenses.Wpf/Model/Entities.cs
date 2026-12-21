using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OfficeExpenses.Wpf.Model
{
    /// <summary>Секретный вопрос для восстановления пароля (таблица СекретныйВопрос).</summary>
    [Table("СекретныйВопрос")]
    public class СекретныйВопрос
    {
        [Key]
        public int КодСекретногоВопроса { get; set; }

        [Required, StringLength(200)]
        [Column("СекретныйВопрос")]
        public string ТекстВопроса { get; set; }

        public virtual ICollection<Пользователь> Пользователи { get; set; } = new List<Пользователь>();
    }

    /// <summary>Пользователь ИС (таблица Пользователь).</summary>
    [Table("Пользователь")]
    public class Пользователь
    {
        [Key]
        public int КодПользователя { get; set; }
        [Required, StringLength(50)] public string Фамилия { get; set; }
        [Required, StringLength(50)] public string Имя { get; set; }
        [Required, StringLength(100)] public string ЭлектроннаяПочта { get; set; }
        [Required, StringLength(64)] public string Пароль { get; set; }
        [Required, StringLength(50)] public string КодовоеСлово { get; set; }
        public int КодСекретногоВопроса { get; set; }
        [Required, StringLength(100)] public string ОтветНаСекретныйВопрос { get; set; }
        [Required, StringLength(30)] public string Роль { get; set; }
        public int? КодСотрудника { get; set; }

        [ForeignKey("КодСекретногоВопроса")]
        public virtual СекретныйВопрос СекретныйВопрос { get; set; }
    }

    /// <summary>Отдел фирмы (таблица Отдел).</summary>
    [Table("Отдел")]
    public class Отдел
    {
        [Key] public int КодОтдела { get; set; }
        [Required, StringLength(100)] public string Название { get; set; }
        public int КоличествоСотрудников { get; set; }
    }

    /// <summary>Вид расхода (таблица ВидРасхода).</summary>
    [Table("ВидРасхода")]
    public class ВидРасхода
    {
        [Key] public int КодВидаРасхода { get; set; }
        [Required, StringLength(100)] public string Название { get; set; }
        [StringLength(300)] public string Описание { get; set; }
        public decimal ПредельнаяСуммаВМесяц { get; set; }
    }

    /// <summary>Документ о расходе (таблица Расход).</summary>
    [Table("Расход")]
    public class Расход
    {
        [Key] public int КодРасхода { get; set; }
        public DateTime ДатаРасхода { get; set; }
        public decimal Сумма { get; set; }
        public int КодВидаРасхода { get; set; }
        public int КодОтдела { get; set; }
        public int КодСотрудника { get; set; }
        [Required, StringLength(30)] public string НомерЧека { get; set; }

        [ForeignKey("КодВидаРасхода")] public virtual ВидРасхода ВидРасхода { get; set; }
        [ForeignKey("КодОтдела")] public virtual Отдел Отдел { get; set; }
    }
}
