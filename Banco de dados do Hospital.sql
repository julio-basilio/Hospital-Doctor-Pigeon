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
    desc_Atend text,
    primary key(cod_Consulta),
    constraint fk_agend_medico foreign key (crm_Med) references Medico(crm_Med),
    constraint fk_agend_paciente foreign key (cpf_Pct) references Paciente(cpf_Pct)
) engine="InnoDB";

select * from Medico;
select * from Paciente;
select * from Consulta;

/*Médico*/
INSERT INTO Medico (crm_Med, nome_Med, espec_Med, fone_Med , email_Med, data_Med ) 
VALUES (493327, "Augusto Ferraz", "Psiquiatria", '(14) 99354-5365', 'AgFerraz@gmail.com',1991-03-10);

/*Paciente*/
INSERT INTO Paciente (cpf_Pct, nome_Pct, date_Pct,  genero_Pct) 
VALUES ("278.156.927-53", "Nycollas Da Silva" , 2005-02-04, "Masculino");

