create database if not exists DoctorPigeon;
use DoctorPigeon;

create table if not exists Medico (
    crm_Med char(6),
    nome_Med varchar(60) not null,
    espec_Med varchar(100) not null,
    fone_Med char(17) not null,
    email_Med varchar(35) not null,
    data_Med date not null,
    primary key(crm_Med)
) engine="InnoDB";

create table if not exists Paciente (
    cpf_Pct char(14),
    nome_Pct varchar(35) not null,
    date_Pct date not null,
    foto_Pct longblob,
    genero_Pct varchar(15) not null, 
    primary key(cpf_Pct)
) engine="InnoDB";

create table if not exists Consulta (
    cod_Consulta int auto_increment,
    crm_Med char(6),
    cpf_Pct char(14),
    data_Agend date not null,
    hora_Agend time not null,
    status_Agend varchar(15) not null,
    desc_Atend varchar(500),
    primary key(cod_Agend),
    constraint fk_agend_medico foreign key (crm_Med) references Medico(crm_Med),
    constraint fk_agend_paciente foreign key (cpf_Pct) references Paciente(cpf_Pct)
) engine="InnoDB";

select * from Medico;
select * from Paciente;
select * from Consulta;

