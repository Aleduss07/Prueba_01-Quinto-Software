using System;
using System.Collections.Generic;
using System.Text;

namespace Lopez_Ango_Software_P01;

public class Appointment
{
    public Guid Id { get; private set; }
    public Guid PatientId { get; private set; }
    public Guid DentistId { get; private set; }
    public AppointmentStatus Status { get; private set; }

    public Appointment(Guid patientId, Guid dentistId)
    {
        Id = Guid.CreateVersion7();
        PatientId = patientId;
        DentistId = dentistId;
        Status = AppointmentStatus.Scheduled;
    }

    public void Cancel()
    {
        if (Status == AppointmentStatus.Completed)
        {
            throw new BusinessRuleException("No se puede cancelar");
        }

        Status = AppointmentStatus.Cancelled;
    }
}
