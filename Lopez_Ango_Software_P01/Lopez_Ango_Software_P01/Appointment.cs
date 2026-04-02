using System;
using System.Collections.Generic;
using System.Text;

namespace Lopez_Ango_Software_P01;

public class Appointment
{
    public Guid Id { get; set; }
    public Guid PatientId { get; set; }
    public Guid DentistId { get; set; }
    public AppointmentStatus Status { get; set; }
    public void Cancel(Appointment appointment)
    {
        if (appointment.Status == AppointmentStatus.Completed)
        {
            throw new Exception("No se puede cancelar");
        }
        appointment.Status = AppointmentStatus.Cancelled;
    }
}
