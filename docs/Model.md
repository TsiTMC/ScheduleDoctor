## Patient
- Id
- First Name
- Last Name
- Email Address (unique)

## Doctor
- Id
- First Name
- Last Name
- Email Address (unique)


## Appointment
- Id
- Title
- Description
- StartTime
- EndTime
- DoctorId *

**Assumption only 1 doctor can be assigned to a patient*


## AppointmentPatient
- PatientId
- AppointmentId
- StatusId


## Status
- Id
- Caption (Scheduled, Checked-In, In Progress, Completed, Cancelled, No-Show)

