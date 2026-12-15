
/* ---------- 1. Удаление старых таблиц (в порядке зависимостей) ---------- */
DROP TABLE IF EXISTS dbo.HR_Vacations;
DROP TABLE IF EXISTS dbo.HR_StaffMovements;
DROP TABLE IF EXISTS dbo.HR_Employees;
DROP TABLE IF EXISTS dbo.HR_VacationTypes;
DROP TABLE IF EXISTS dbo.HR_Positions;
DROP TABLE IF EXISTS dbo.HR_Users;
DROP TABLE IF EXISTS dbo.HR_Roles;
GO

/* ---------- 2. Справочники ---------- */
CREATE TABLE dbo.HR_Roles (
    RoleId   int           NOT NULL,
    RoleName nvarchar(50)  NOT NULL,
    CONSTRAINT PK_HR_Roles PRIMARY KEY (RoleId),
    CONSTRAINT UQ_HR_Roles_Name UNIQUE (RoleName)
);

CREATE TABLE dbo.HR_VacationTypes (
    VacationTypeId int IDENTITY(1,1) NOT NULL,
    TypeName       nvarchar(100)     NOT NULL,
    CONSTRAINT PK_HR_VacationTypes PRIMARY KEY (VacationTypeId),
    CONSTRAINT UQ_HR_VacationTypes_Name UNIQUE (TypeName)
);

CREATE TABLE dbo.HR_Positions (
    PositionId   int IDENTITY(1,1) NOT NULL,
    Title        nvarchar(100)     NOT NULL,
    Salary       decimal(10,2)     NOT NULL,
    Requirements nvarchar(500)     NULL,
    CONSTRAINT PK_HR_Positions PRIMARY KEY (PositionId),
    CONSTRAINT UQ_HR_Positions_Title UNIQUE (Title),
    CONSTRAINT CK_HR_Positions_Salary CHECK (Salary > 0)
);

/* ---------- 3. Пользователи системы ---------- */
CREATE TABLE dbo.HR_Users (
    UserId       int IDENTITY(1,1) NOT NULL,
    Login        nvarchar(50)      NOT NULL,
    PasswordHash nvarchar(100)     NOT NULL,
    RoleId       int               NOT NULL,
    IsActive     bit               NOT NULL CONSTRAINT DF_HR_Users_IsActive DEFAULT (1),
    CONSTRAINT PK_HR_Users PRIMARY KEY (UserId),
    CONSTRAINT UQ_HR_Users_Login UNIQUE (Login),
    CONSTRAINT FK_HR_Users_Roles FOREIGN KEY (RoleId) REFERENCES dbo.HR_Roles (RoleId),
    CONSTRAINT CK_HR_Users_Login CHECK (LEN(Login) >= 3)
);

/* ---------- 4. Сотрудники ---------- */
CREATE TABLE dbo.HR_Employees (
    EmployeeId     int IDENTITY(1,1) NOT NULL,
    FullName       nvarchar(150)     NOT NULL,
    BirthDate      date              NOT NULL,
    PassportNumber char(10)          NOT NULL,
    Address        nvarchar(250)     NOT NULL,
    Phone          nvarchar(12)      NOT NULL,
    Education      nvarchar(50)      NOT NULL,
    IsActive       bit               NOT NULL CONSTRAINT DF_HR_Employees_IsActive DEFAULT (1),
    CONSTRAINT PK_HR_Employees PRIMARY KEY (EmployeeId),
    CONSTRAINT UQ_HR_Employees_Passport UNIQUE (PassportNumber),
    CONSTRAINT CK_HR_Employees_Passport CHECK (PassportNumber LIKE '[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'),
    CONSTRAINT CK_HR_Employees_Phone CHECK (Phone LIKE '+7[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'),
    CONSTRAINT CK_HR_Employees_BirthDate CHECK (BirthDate < CAST(GETDATE() AS date)),
    CONSTRAINT CK_HR_Employees_Education CHECK (Education IN (N'Среднее профессиональное', N'Высшее', N'Неоконченное высшее'))
);
CREATE INDEX IX_HR_Employees_FullName ON dbo.HR_Employees (FullName);

/* ---------- 5. История кадровых событий ---------- */
CREATE TABLE dbo.HR_StaffMovements (
    MovementId   int IDENTITY(1,1) NOT NULL,
    EmployeeId   int               NOT NULL,
    PositionId   int               NOT NULL,
    MovementType nvarchar(20)      NOT NULL,
    MovementDate date              NOT NULL,
    Reason       nvarchar(250)     NOT NULL,
    CONSTRAINT PK_HR_StaffMovements PRIMARY KEY (MovementId),
    CONSTRAINT FK_HR_StaffMovements_Employees FOREIGN KEY (EmployeeId) REFERENCES dbo.HR_Employees (EmployeeId),
    CONSTRAINT FK_HR_StaffMovements_Positions FOREIGN KEY (PositionId) REFERENCES dbo.HR_Positions (PositionId),
    CONSTRAINT CK_HR_StaffMovements_Type CHECK (MovementType IN (N'Прием', N'Перевод', N'Увольнение'))
);
CREATE INDEX IX_HR_StaffMovements_Employee ON dbo.HR_StaffMovements (EmployeeId, MovementDate);
CREATE INDEX IX_HR_StaffMovements_Date ON dbo.HR_StaffMovements (MovementDate);

/* ---------- 6. Отпуска ---------- */
CREATE TABLE dbo.HR_Vacations (
    VacationId     int IDENTITY(1,1) NOT NULL,
    EmployeeId     int               NOT NULL,
    VacationTypeId int               NOT NULL,
    StartDate      date              NOT NULL,
    EndDate        date              NOT NULL,
    CONSTRAINT PK_HR_Vacations PRIMARY KEY (VacationId),
    CONSTRAINT FK_HR_Vacations_Employees FOREIGN KEY (EmployeeId) REFERENCES dbo.HR_Employees (EmployeeId),
    CONSTRAINT FK_HR_Vacations_Types FOREIGN KEY (VacationTypeId) REFERENCES dbo.HR_VacationTypes (VacationTypeId),
    CONSTRAINT CK_HR_Vacations_Dates CHECK (EndDate >= StartDate)
);
CREATE INDEX IX_HR_Vacations_Employee ON dbo.HR_Vacations (EmployeeId, StartDate);
GO

/* ---------- 7. Начальные данные: роли и типы отпусков ---------- */
INSERT INTO dbo.HR_Roles (RoleId, RoleName) VALUES
 (1, N'Администратор'), (2, N'Кадровик'), (3, N'Руководитель');

INSERT INTO dbo.HR_VacationTypes (TypeName) VALUES
 (N'Ежегодный оплачиваемый'), (N'Дополнительный'), (N'Учебный'),
 (N'Без сохранения заработной платы'), (N'По беременности и родам');

/* ---------- 8. Начальные данные: должности ---------- */
INSERT INTO dbo.HR_Positions (Title, Salary, Requirements) VALUES
 (N'Директор',                   150000, N'Высшее образование, стаж руководящей работы от 5 лет'),
 (N'Главный бухгалтер',           90000, N'Высшее экономическое образование, стаж от 5 лет'),
 (N'Менеджер по персоналу',       60000, N'Высшее образование, знание трудового законодательства'),
 (N'Инспектор по кадрам',         50000, N'Среднее профессиональное образование, опыт кадрового делопроизводства'),
 (N'Программист',                100000, N'Высшее или среднее профессиональное образование в области ИТ'),
 (N'Системный администратор',     80000, N'Среднее профессиональное образование, опыт администрирования'),
 (N'Юрист',                       85000, N'Высшее юридическое образование'),
 (N'Секретарь',                   40000, N'Среднее образование, владение офисными программами');
/* Идентификаторы должностей: 1 Директор, 2 Главный бухгалтер, 3 Менеджер по персоналу,
   4 Инспектор по кадрам, 5 Программист, 6 Системный администратор, 7 Юрист, 8 Секретарь */

/* ---------- 9. Начальные данные: пользователи ----------
   Пароли (хеш BCrypt): admin - Admin123!, kadrovik - Kadr123!, rukovoditel - Boss123!
   После первого входа пароли необходимо сменить. */
INSERT INTO dbo.HR_Users (Login, PasswordHash, RoleId) VALUES
 (N'admin',       N'$2b$11$1QzCoWDHk/zrbt0z5XHJpOinvSy4qFKsU28IxV82IJCL2/0lhEOA.', 1),
 (N'kadrovik',    N'$2b$11$SmSKugLdx/SCoa12/4sAKOgurCvpFyFlSYHkrAvBY0hZf5hpvaHDW', 2),
 (N'rukovoditel', N'$2b$11$8UVcwWwCP4EV7ucLGGiFKepQ5bEvC0hXLA7rbnqgggj2Yv21nsqr6', 3);

/* ---------- 10. Начальные данные: сотрудники ---------- */
INSERT INTO dbo.HR_Employees (FullName, BirthDate, PassportNumber, Address, Phone, Education, IsActive) VALUES
 (N'Орлов Сергей Викторович',     '1978-02-11', '7801100001', N'г. Ярославль, пр-т Ленина, д. 15, кв. 42',       '+79105550001', N'Высшее', 1),
 (N'Белова Марина Анатольевна',   '1983-07-22', '7803100002', N'г. Ярославль, ул. Свободы, д. 8, кв. 17',        '+79105550002', N'Высшее', 1),
 (N'Кузнецова Ольга Игоревна',    '1990-11-05', '7804100003', N'г. Ярославль, ул. Победы, д. 21, кв. 5',         '+79105550003', N'Высшее', 1),
 (N'Соколов Дмитрий Алексеевич',  '1992-05-30', '7805100004', N'г. Ярославль, Московский пр-т, д. 112, кв. 63',  '+79105550004', N'Среднее профессиональное', 1),
 (N'Васильев Андрей Николаевич',  '1988-01-17', '7806100005', N'г. Ярославль, ул. Чкалова, д. 3, кв. 29',        '+79105550005', N'Высшее', 1),
 (N'Морозова Елена Сергеевна',    '1995-09-09', '7807100006', N'г. Ярославль, ул. Республиканская, д. 34, кв. 11','+79105550006', N'Высшее', 1),
 (N'Фёдоров Игорь Павлович',      '1975-12-03', '7808100007', N'г. Ярославль, ул. Нахимсона, д. 6, кв. 80',      '+79105550007', N'Среднее профессиональное', 0),
 (N'Никитина Анна Дмитриевна',    '2001-04-25', '7809100008', N'г. Ярославль, ул. Тургенева, д. 12, кв. 33',     '+79105550008', N'Неоконченное высшее', 1),
 (N'Попов Максим Олегович',       '1993-06-18', '7810100009', N'г. Ярославль, ул. Громова, д. 19, кв. 71',       '+79105550009', N'Высшее', 1),
 (N'Григорьева Татьяна Ивановна', '1986-10-12', '7811100010', N'г. Ярославль, ул. Урицкого, д. 40, кв. 9',       '+79105550010', N'Высшее', 1),
 (N'Лебедев Артём Романович',     '1999-08-08', '7812100011', N'г. Ярославль, ул. Некрасова, д. 27, кв. 54',     '+79105550011', N'Среднее профессиональное', 0),
 (N'Захарова Виктория Андреевна', '1997-02-28', '7813100012', N'г. Ярославль, ул. Кузнецова, д. 5, кв. 22',      '+79105550012', N'Высшее', 1);

/* ---------- 11. Начальные данные: кадровые события ---------- */
INSERT INTO dbo.HR_StaffMovements (EmployeeId, PositionId, MovementType, MovementDate, Reason) VALUES
 (1,  1, N'Прием',      '2012-03-01', N'Прием на работу'),
 (2,  2, N'Прием',      '2014-09-01', N'Прием на работу'),
 (3,  3, N'Прием',      '2016-04-04', N'Прием на работу'),
 (4,  4, N'Прием',      '2019-02-11', N'Прием на работу'),
 (5,  6, N'Прием',      '2017-08-14', N'Прием на работу'),
 (5,  5, N'Перевод',    '2020-03-02', N'Перевод по результатам аттестации'),
 (6,  7, N'Прием',      '2020-10-05', N'Прием на работу'),
 (7,  6, N'Прием',      '2013-05-20', N'Прием на работу'),
 (7,  6, N'Увольнение', '2025-08-29', N'По собственному желанию'),
 (8,  8, N'Прием',      '2023-09-01', N'Прием на работу'),
 (9,  5, N'Прием',      '2021-03-15', N'Прием на работу'),
 (10, 3, N'Прием',      '2018-01-09', N'Прием на работу'),
 (11, 8, N'Прием',      '2024-02-12', N'Прием на работу'),
 (11, 8, N'Увольнение', '2025-12-01', N'Окончание срока трудового договора'),
 (12, 7, N'Прием',      '2022-11-14', N'Прием на работу');

/* ---------- 12. Начальные данные: отпуска ---------- */
INSERT INTO dbo.HR_Vacations (EmployeeId, VacationTypeId, StartDate, EndDate) VALUES
 (1,  1, '2026-07-06', '2026-07-19'),
 (2,  1, '2026-08-03', '2026-08-16'),
 (3,  1, '2026-06-15', '2026-06-28'),
 (4,  1, '2026-12-21', '2027-01-03'),
 (5,  3, '2026-05-18', '2026-05-31'),
 (6,  1, '2026-09-07', '2026-09-20'),
 (9,  1, '2026-01-12', '2026-01-25'),
 (10, 2, '2026-10-12', '2026-10-18'),
 (12, 4, '2026-11-02', '2026-11-06');
GO

/* ---------- 13. Проверка ---------- */
SELECT N'HR_Roles' AS TableName, COUNT(*) AS RecordCount FROM dbo.HR_Roles
UNION ALL SELECT N'HR_Users', COUNT(*) FROM dbo.HR_Users
UNION ALL SELECT N'HR_Positions', COUNT(*) FROM dbo.HR_Positions
UNION ALL SELECT N'HR_Employees', COUNT(*) FROM dbo.HR_Employees
UNION ALL SELECT N'HR_StaffMovements', COUNT(*) FROM dbo.HR_StaffMovements
UNION ALL SELECT N'HR_VacationTypes', COUNT(*) FROM dbo.HR_VacationTypes
UNION ALL SELECT N'HR_Vacations', COUNT(*) FROM dbo.HR_Vacations;
GO
