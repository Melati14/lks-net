using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LKS_NET
{
    internal class data
    {
    }
}

// CREATE TABLE Users ( 
// UserID INT IDENTITY(1, 1) PRIMARY KEY,
// sername VARCHAR(50) NOT NULL,
// Password VARCHAR(255) NOT NULL,
// Role VARCHAR(20) NOT NULL  
// );

// CREATE TABLE Categories ( CategoryID INT IDENTITY(1,1) PRIMARY KEY, CategoryName VARCHAR(50) NOT NULL );

//CREATE TABLE Tasks ( TaskID INT IDENTITY(1, 1) PRIMARY KEY,Title VARCHAR(100) NOT NULL,Description TEXT,Status VARCHAR(20) DEFAULT 'Pending',CategoryID INT FOREIGN KEY REFERENCES Categories (CategoryID),UserID INT FOREIGN KEY REFERENCES Users(UserID) );

//INSERT INTO Users (Username, Password, Role) VALUES  ('admin', 'admin', 'Admin'), ('user', 'user', 'User');