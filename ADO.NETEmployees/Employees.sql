CREATE DATABASE Employees;
USE Employees;
CREATE TABLE Employee(
	id INT PRIMARY KEY IDENTITY(101,1),
	name VARCHAR(50),
	department VARCHAR(50),
	salary MONEY
);

INSERT INTO Employee VALUES
('Ramu','IT',15000),
('Raju','IT',20000),
('Pradeep','HR',22000);

ALTER TABLE Employee
ALTER COLUMN salary Decimal;

SELECT * FROM Employee;
