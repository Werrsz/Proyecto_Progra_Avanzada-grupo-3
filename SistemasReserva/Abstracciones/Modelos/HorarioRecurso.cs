namespace Abstracciones.Modelos;

public class HorarioRecurso
{
    public int IdHorario { get; set; }
    public int IdRecurso { get; set; }
    public DayOfWeek DiaSemana { get; set; }
    public TimeOnly HoraApertura { get; set; }
    public TimeOnly HoraCierre { get; set; }
}
