create database Sweeft

use Sweeft

create table Teacher
(
	TeacherId int identity(1,1) primary key,
	FirstName nvarchar(50) not null,
	LastName nvarchar(50) not null,
	Sex char(1) check (Sex in ('M','F')) not null,
	Subject nvarchar(100) not null
)


create table Pupil
(
	PupilId int identity(1,1) primary key,
	FirstName nvarchar(50) not null,
	LastName nvarchar(50) not null,
	Sex char(1) check (Sex in ('M','F')) not null,
	ClassNo nvarchar(50) not null
)

create table TeacherPupil
(
	TeacherId int not null,
	PupilId int not null,

	primary key (TeacherId, PupilId),
	foreign key (TeacherId) references Teacher(TeacherId),
	foreign key (PupilId) references Pupil(PupilId),
)

insert into Teacher
values
	('Manana', 'Khachidze', 'F', 'History'),
	('Magda', 'Tsintsadze', 'F', 'Biology'),
	('Zaza', 'Khechinashvili', 'M', 'Mathematics')

insert into Pupil
values
	('John', 'Doe', 'M', '8A'),
	(N'გიორგი', 'Doe', 'M', '7B'),
	('Jane', 'Doe', 'F', '6A')

insert into TeacherPupil
values
	(1, 4),
	(1, 5),
	(1, 6),
	(2, 5),
	(3, 6)

select TeacherId
from TeacherPupil
where PupilId = (select PupilId
from Pupil
where FirstName = N'გიორგი')