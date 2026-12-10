select D.Titulo, D.FechaLanzamiento, E.Descripcion from DISCOS D, ESTILOS E
where D.IdEstilo = E.Id

select * from ESTILOS

insert into ESTILOS values
('Kpop')

insert into TIPOSEDICION values
('Pasta')

select * from DISCOS

update DISCOS set FechaLanzamiento = 1966-10-04 where id = 3

delete DISCOS where id = 7

select d.Titulo, e.Descripcion from DISCOS D, ESTILOS E
where d.IdEstilo = e.Id

select d.Titulo, e.Descripcion, t.Descripcion from DISCOS D, ESTILOS E, TIPOSEDICION T
where d.IdEstilo = e.Id and d.IdTipoEdicion = t.Id


select * from DISCOS where Titulo LIKE '%ho%'