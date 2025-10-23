# Doctors' Scheduling System

## Audience
- Doctors' practice
- Patients

### Doctors' practice expect
To be able to use the system to:

- Create appointments
- Update appointments
- Delete / cancel appointments
- List scheduled appointments (w/ filtering capabilities)

### Patients expect
- To be able to be notified of their appoints
- And be able to Accept or Reject appointments.




## EF Setup

Inside the WebApi I ran:
dotnet ef migrations add InitialEFSetup --project ..\ScheduleDoctor.Persistence

dotnet ef database update --project ..\ScheduleDoctor.Persistence


## Not completed. Not currently in a useful state
Creating a CLI client,
finishing all entity controllers

