select c.Id,c.Description,c.LocationId,l.Id,l.LocationName from CalendarEntry c
left join Location l
on c.LocationId = l.Id


select Count(*), Description from CalendarEntry
group by Description
