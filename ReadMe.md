 # ASSIGNMENT: Create an application that store a file in db in binary format, using memory stream, convert the file to binary data and store it in the db.


 # 📂 File Storage in Database (Binary + String Representation)

## 📌 Overview
This project is a **C# console application** that demonstrates how to store and retrieve files (e.g., images) from a **PostgreSQL database** in both **binary format** and **string (Base64) format**.  

It makes use of:
- ✅ `MemoryStream`  
- ✅ Binary conversion (`byte[]`)  
- ✅ Base64 string conversion  
- ✅ PostgreSQL with `Npgsql`  

---

## 🚀 Features
- 🔹 User enters table name (validated for length and characters).  
- 🔹 Reads file from disk.  
- 🔹 Converts file into:
  - **Binary** (`bytea`)  
  - **String** (Base64 `text`)  
- 🔹 Inserts file into the database.  
- 🔹 Retrieves file back and reconstructs it from binary/string.  

---

## 🛠️ Technologies Used
| Component         | Description |
|-------------------|-------------|
| **C# .NET**       | Core programming language |
| **PostgreSQL**    | Database for storing files |
| **Npgsql**        | .NET Data Provider for PostgreSQL |
| **MemoryStream**  | In-memory stream to handle file data |

---

## 📋 Database Schema
Each table should follow this structure:

```sql
CREATE TABLE "YourTableName" (
    Id SERIAL PRIMARY KEY,
    FileName VARCHAR(255),
    FileByte BYTEA,
    FileString TEXT
);
