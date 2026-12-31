using Microsoft.Data.Sqlite;

namespace FakeSocialWebClean.Models;

public static class CaseRepository
{
    private const string ConnectionString = "Data Source=fake-social-clean.db";

    static CaseRepository()
    {
        EnsureCreated();
    }

    private static void EnsureCreated()
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = @"
            CREATE TABLE IF NOT EXISTS Cases (
                CaseId TEXT PRIMARY KEY,
                ApplicantName TEXT NOT NULL,
                ServiceType TEXT NOT NULL,
                Status TEXT NOT NULL
            );";
        command.ExecuteNonQuery();
        try
        {
            command.CommandText = "ALTER TABLE Cases ADD COLUMN CreatedAt TEXT NOT NULL DEFAULT '';";
            command.ExecuteNonQuery();
        }
        catch (SqliteException)
        {

        }

        command.CommandText = @"
    CREATE TABLE IF NOT EXISTS AuditLog (
        Id INTEGER PRIMARY KEY AUTOINCREMENT,
        CaseId TEXT NOT NULL,
        Action TEXT NOT NULL,
        CreatedAt TEXT NOT NULL
    );";
        command.ExecuteNonQuery();
        try { command.CommandText = "ALTER TABLE AuditLog ADD COLUMN Operator TEXT NOT NULL DEFAULT '';"; command.ExecuteNonQuery(); } catch (SqliteException) { }

        command.CommandText = @"
    CREATE TABLE IF NOT EXISTS Repairs (
        Id INTEGER PRIMARY KEY AUTOINCREMENT,
        Title TEXT NOT NULL,
        Location TEXT NOT NULL,
        Status TEXT NOT NULL,
        CreatedAt TEXT NOT NULL
    );";
        command.ExecuteNonQuery();

        try { command.CommandText = "ALTER TABLE Repairs ADD COLUMN ContactName TEXT NOT NULL DEFAULT '';"; command.ExecuteNonQuery(); } catch (SqliteException) { }
        try { command.CommandText = "ALTER TABLE Repairs ADD COLUMN Phone TEXT NOT NULL DEFAULT '';"; command.ExecuteNonQuery(); } catch (SqliteException) { }
        try { command.CommandText = "ALTER TABLE Repairs ADD COLUMN District TEXT NOT NULL DEFAULT '';"; command.ExecuteNonQuery(); } catch (SqliteException) { }
        try { command.CommandText = "ALTER TABLE Repairs ADD COLUMN AssignedTo TEXT NOT NULL DEFAULT '';"; command.ExecuteNonQuery(); } catch (SqliteException) { }
        try { command.CommandText = "ALTER TABLE Repairs ADD COLUMN CreatedBy TEXT NOT NULL DEFAULT '';"; command.ExecuteNonQuery(); } catch (SqliteException) { }
        try { command.CommandText = "ALTER TABLE Repairs ADD COLUMN Priority TEXT NOT NULL DEFAULT '中';"; command.ExecuteNonQuery(); } catch (SqliteException) { }
        command.CommandText = @"
CREATE TABLE IF NOT EXISTS RepairComments (
Id INTEGER PRIMARY KEY AUTOINCREMENT,
RepairId INTEGER NOT NULL,
Author TEXT NOT NULL,
Content TEXT NOT NULL,
CreatedAt TEXT NOT NULL
);";
        command.ExecuteNonQuery();
        command.CommandText = @"
CREATE TABLE IF NOT EXISTS CommentReads (
CommentId INTEGER NOT NULL,
Username TEXT NOT NULL,
PRIMARY KEY (CommentId, Username)
);";
        command.ExecuteNonQuery();
        command.CommandText = @"
CREATE TABLE IF NOT EXISTS Groups (
Id INTEGER PRIMARY KEY AUTOINCREMENT,
Name TEXT NOT NULL,
Leader TEXT NOT NULL,
MemberCount INTEGER NOT NULL,
District TEXT NOT NULL,
CreatedAt TEXT NOT NULL
);";
        command.ExecuteNonQuery();
        command.CommandText = @"
CREATE TABLE IF NOT EXISTS Attachments (
Id INTEGER PRIMARY KEY AUTOINCREMENT,
CaseId TEXT NOT NULL,
FileName TEXT NOT NULL,
StoredName TEXT NOT NULL,
UploadedAt TEXT NOT NULL
);";
        command.ExecuteNonQuery();
        command.CommandText = @"
CREATE TABLE IF NOT EXISTS GroupMembers (
Id INTEGER PRIMARY KEY AUTOINCREMENT,
GroupId INTEGER NOT NULL,
Name TEXT NOT NULL,
Role TEXT NOT NULL,
JoinedAt TEXT NOT NULL
);";
        command.ExecuteNonQuery();
        command.CommandText = @"
INSERT INTO GroupMembers (GroupId, Name, Role, JoinedAt)
SELECT Id, Leader, '負責人', date('now', 'localtime') FROM Groups
WHERE NOT EXISTS (SELECT 1 FROM GroupMembers WHERE GroupMembers.GroupId = Groups.Id AND GroupMembers.Name = Groups.Leader);";
        command.ExecuteNonQuery();
        command.CommandText = "UPDATE Groups SET MemberCount = (SELECT COUNT(*) FROM GroupMembers WHERE GroupId = Groups.Id);";
        command.ExecuteNonQuery();
        command.CommandText = @"
CREATE TABLE IF NOT EXISTS Users (
Username TEXT PRIMARY KEY,
PasswordHash TEXT NOT NULL,
Role TEXT NOT NULL
);";
        command.ExecuteNonQuery();
        try { command.CommandText = "ALTER TABLE Users ADD COLUMN FailedCount INTEGER NOT NULL DEFAULT 0;"; command.ExecuteNonQuery(); } catch (SqliteException) { }
        try { command.CommandText = "ALTER TABLE Users ADD COLUMN LockedUntil TEXT NOT NULL DEFAULT '';"; command.ExecuteNonQuery(); } catch (SqliteException) { }
        command.CommandText = "INSERT OR IGNORE INTO Users (Username, PasswordHash, Role) VALUES ('admin', $adminHash, 'Admin'), ('user', $userHash, 'User');";
        command.Parameters.AddWithValue("$adminHash", HashPassword("1234"));
        command.Parameters.AddWithValue("$userHash", HashPassword("1234"));
        command.ExecuteNonQuery();
        command.Parameters.Clear();
        try
        {
            command.CommandText = "ALTER TABLE Cases ADD COLUMN UpdatedAt TEXT NOT NULL DEFAULT '';";
            command.ExecuteNonQuery();
        }
        catch (SqliteException)
        {
        }

        command.CommandText = @"
    UPDATE Cases SET CreatedAt = datetime('now', 'localtime') WHERE CreatedAt = '';
    UPDATE Cases SET UpdatedAt = datetime('now', 'localtime') WHERE UpdatedAt = '';";
        command.ExecuteNonQuery();

        command.CommandText = "SELECT COUNT(*) FROM Cases;";
        var count = Convert.ToInt32(command.ExecuteScalar());

        if (count == 0)
        {
            Add(new CaseRecord { CaseId = "A001", ApplicantName = "假個案甲", ServiceType = "生活補助", Status = "待審核" });
            Add(new CaseRecord { CaseId = "A002", ApplicantName = "假個案乙", ServiceType = "急難救助", Status = "已核准" });
            Add(new CaseRecord { CaseId = "A003", ApplicantName = "假個案丙", ServiceType = "長照服務", Status = "待審核" });
        }

        command.CommandText = @"
            CREATE TABLE IF NOT EXISTS CaseSequence (
                Id INTEGER PRIMARY KEY CHECK (Id = 1),
                NextNumber INTEGER NOT NULL
            );
            INSERT OR IGNORE INTO CaseSequence (Id, NextNumber)
            SELECT 1, COALESCE(MAX(CAST(substr(CaseId, 2) AS INTEGER)), 0) + 1 FROM Cases;";
        command.ExecuteNonQuery();
    }

    public static List<CaseRecord> GetAll()
    {
        var cases = new List<CaseRecord>();

        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "SELECT CaseId, ApplicantName, ServiceType, Status, CreatedAt, UpdatedAt FROM Cases;";

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            cases.Add(new CaseRecord
            {
                CaseId = reader.GetString(0),
                ApplicantName = reader.GetString(1),
                ServiceType = reader.GetString(2),
                Status = reader.GetString(3),
                CreatedAt = DateTime.TryParse(reader.GetString(4), out var created) ? created : default,
                UpdatedAt = DateTime.TryParse(reader.GetString(5), out var updated) ? updated : default
            });
        }

        return cases;
    }

    public static List<CaseRecord> GetPage(int page, int pageSize)
    {
        var cases = new List<CaseRecord>();
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT CaseId, ApplicantName, ServiceType, Status, CreatedAt, UpdatedAt FROM Cases ORDER BY CaseId LIMIT $size OFFSET $skip;";
        command.Parameters.AddWithValue("$size", pageSize);
        command.Parameters.AddWithValue("$skip", (page - 1) * pageSize);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            cases.Add(new CaseRecord
            {
                CaseId = reader.GetString(0),
                ApplicantName = reader.GetString(1),
                ServiceType = reader.GetString(2),
                Status = reader.GetString(3),
                CreatedAt = DateTime.TryParse(reader.GetString(4), out var created) ? created : default,
                UpdatedAt = DateTime.TryParse(reader.GetString(5), out var updated) ? updated : default
            });
        }
        return cases;
    }

    public static int CountAll()
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM Cases;";
        return Convert.ToInt32(command.ExecuteScalar());
    }

    public static CaseRecord? GetById(string id)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "SELECT CaseId, ApplicantName, ServiceType, Status, CreatedAt, UpdatedAt FROM Cases WHERE CaseId = $id;";
        command.Parameters.AddWithValue("$id", id);

        using var reader = command.ExecuteReader();
        if (!reader.Read())
        {
            return null;
        }

        return new CaseRecord
        {
            CaseId = reader.GetString(0),
            ApplicantName = reader.GetString(1),
            ServiceType = reader.GetString(2),
            Status = reader.GetString(3),
            CreatedAt = DateTime.TryParse(reader.GetString(4), out var created) ? created : default,
            UpdatedAt = DateTime.TryParse(reader.GetString(5), out var updated) ? updated : default
        };
    }

    public static void Add(CaseRecord record, string operatorName = "")
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = @"
            INSERT INTO Cases (CaseId, ApplicantName, ServiceType, Status,CreatedAt,UpdatedAt)
            VALUES ($caseId, $name, $service, $status,$created,$updated);";
        command.Parameters.AddWithValue("$caseId", record.CaseId);
        command.Parameters.AddWithValue("$name", record.ApplicantName);
        command.Parameters.AddWithValue("$service", record.ServiceType);
        command.Parameters.AddWithValue("$status", record.Status);
        command.Parameters.AddWithValue("$created", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        command.Parameters.AddWithValue("$updated", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        command.ExecuteNonQuery();
        Log(record.CaseId, "新增", operatorName);
    }

    public static void Update(CaseRecord record, string operatorName = "")
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = @"
            UPDATE Cases
            SET ApplicantName = $name, ServiceType = $service, Status = $status, UpdatedAt=$updated
            WHERE CaseId = $caseId;";
        command.Parameters.AddWithValue("$name", record.ApplicantName);
        command.Parameters.AddWithValue("$service", record.ServiceType);
        command.Parameters.AddWithValue("$status", record.Status);
        command.Parameters.AddWithValue("$caseId", record.CaseId);
        command.Parameters.AddWithValue("$updated", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        command.ExecuteNonQuery();
        Log(record.CaseId, "編輯", operatorName);
    }

    public static void Delete(string id, string operatorName = "")
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Cases WHERE CaseId = $id;";
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
        Log(id, "刪除", operatorName);
    }

    public static Dictionary<string, int> CountByStatus()
    {
        var counts = new Dictionary<string, int>();

        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Status, COUNT(*) FROM Cases GROUP BY Status;";

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            counts[reader.GetString(0)] = reader.GetInt32(1);
        }

        return counts;
    }

    public static string NextCaseId()
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();

        using var transaction = connection.BeginTransaction(deferred: false);
        using var command = connection.CreateCommand();
        command.Transaction = transaction;

        command.CommandText = "SELECT NextNumber FROM CaseSequence WHERE Id = 1;";
        var number = Convert.ToInt32(command.ExecuteScalar());

        command.CommandText = "UPDATE CaseSequence SET NextNumber = NextNumber + 1 WHERE Id = 1;";
        command.ExecuteNonQuery();

        transaction.Commit();
        return $"A{number:D3}";
    }

    public static void Log(string caseId, string action, string operatorName = "")
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO AuditLog (CaseId, Action, CreatedAt, Operator) VALUES ($id, $action, $time, $operator);";
        command.Parameters.AddWithValue("$id", caseId);
        command.Parameters.AddWithValue("$action", action);
        command.Parameters.AddWithValue("$time", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        command.Parameters.AddWithValue("$operator", operatorName);
        command.ExecuteNonQuery();
    }

    public static List<(string CaseId, string Action, string CreatedAt, string Operator)> GetLogs(string operatorName = "", string action = "")
    {
        var logs = new List<(string, string, string, string)>();
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = @"
        SELECT CaseId, Action, CreatedAt, Operator FROM AuditLog
        WHERE ($operator = '' OR Operator LIKE '%' || $operator || '%')
          AND ($action = '' OR Action = $action)
        ORDER BY Id DESC LIMIT 50;";
        command.Parameters.AddWithValue("$operator", operatorName);
        command.Parameters.AddWithValue("$action", action);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            logs.Add((reader.GetString(0), reader.GetString(1), reader.GetString(2), reader.GetString(3)));
        }
        return logs;
    }



    public static List<RepairRecord> GetRepairs()
    {
        EnsureCreated();
        var list = new List<RepairRecord>();
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Title, Location, Status, CreatedAt, ContactName, Phone, District, AssignedTo, CreatedBy, Priority FROM Repairs ORDER BY CASE Priority WHEN '高' THEN 0 WHEN '中' THEN 1 ELSE 2 END, Id DESC;";
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new RepairRecord
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                Location = reader.GetString(2),
                Status = reader.GetString(3),
                CreatedAt = reader.GetString(4),
                ContactName = reader.GetString(5),
                Phone = reader.GetString(6),
                District = reader.GetString(7),
                AssignedTo = reader.GetString(8),
                CreatedBy = reader.GetString(9),
                Priority = reader.GetString(10)
            });
        }
        return list;
    }

    public static void AddRepair(RepairRecord record)
    {
        EnsureCreated();
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO Repairs (Title, Location, Status, CreatedAt, ContactName, Phone, District, CreatedBy, Priority) VALUES ($title, $location, $status, $created, $contact, $phone, $district, $createdBy, $priority);";
        command.Parameters.AddWithValue("$title", record.Title);
        command.Parameters.AddWithValue("$location", record.Location);
        command.Parameters.AddWithValue("$status", record.Status);
        command.Parameters.AddWithValue("$created", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        command.Parameters.AddWithValue("$contact", record.ContactName);
        command.Parameters.AddWithValue("$phone", record.Phone);
        command.Parameters.AddWithValue("$district", record.District);
        command.Parameters.AddWithValue("$createdBy", record.CreatedBy);
        command.Parameters.AddWithValue("$priority", record.Priority);
        command.ExecuteNonQuery();
    }
    public static void UpdateRepairStatus(int id, string status)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE Repairs SET Status = $status WHERE Id = $id;";
        command.Parameters.AddWithValue("$status", status);
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }
    public static void AssignRepair(int id, string engineer)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE Repairs SET AssignedTo = $engineer, Status = '處理中' WHERE Id = $id;";
        command.Parameters.AddWithValue("$engineer", engineer);
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }

    public static void DeleteRepair(int id)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Repairs WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }
    public static List<GroupRecord> GetGroups()
    {
        EnsureCreated();
        var list = new List<GroupRecord>();
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Name, Leader, MemberCount, District, CreatedAt FROM Groups ORDER BY Id DESC;";
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new GroupRecord
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Leader = reader.GetString(2),
                MemberCount = reader.GetInt32(3),
                District = reader.GetString(4),
                CreatedAt = reader.GetString(5)
            });
        }
        return list;
    }
    public static List<RepairComment> GetRepairComments()
    {
        EnsureCreated();
        var list = new List<RepairComment>();
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, RepairId, Author, Content, CreatedAt FROM RepairComments ORDER BY Id;";
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new RepairComment
            {
                Id = reader.GetInt32(0),
                RepairId = reader.GetInt32(1),
                Author = reader.GetString(2),
                Content = reader.GetString(3),
                CreatedAt = reader.GetString(4)
            });
        }
        return list;
    }

    public static void AddRepairComment(RepairComment comment)
    {
        EnsureCreated();
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO RepairComments (RepairId, Author, Content, CreatedAt) VALUES ($repairId, $author, $content, $created);";
        command.Parameters.AddWithValue("$repairId", comment.RepairId);
        command.Parameters.AddWithValue("$author", comment.Author);
        command.Parameters.AddWithValue("$content", comment.Content);
        command.Parameters.AddWithValue("$created", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        command.ExecuteNonQuery();
    }
    public static int CountUnreadComments(string username, bool isAdmin)
    {
        EnsureCreated();
        var repairs = GetRepairs();
        var comments = GetRepairComments();
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT CommentId FROM CommentReads WHERE Username = $username;";
        command.Parameters.AddWithValue("$username", username);
        var readIds = new HashSet<int>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            readIds.Add(reader.GetInt32(0));
        }
        return comments.Count(c =>
            c.Author != username &&
            !readIds.Contains(c.Id) &&
            repairs.Any(r => r.Id == c.RepairId && CanCommentRepair(r, username, isAdmin)));
    }

    public static void MarkCommentsRead(string username, bool isAdmin)
    {
        EnsureCreated();
        var repairs = GetRepairs();
        var comments = GetRepairComments();
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        foreach (var comment in comments.Where(c =>
            c.Author != username &&
            repairs.Any(r => r.Id == c.RepairId && CanCommentRepair(r, username, isAdmin))))
        {
            using var command = connection.CreateCommand();
            command.CommandText = "INSERT OR IGNORE INTO CommentReads (CommentId, Username) VALUES ($commentId, $username);";
            command.Parameters.AddWithValue("$commentId", comment.Id);
            command.Parameters.AddWithValue("$username", username);
            command.ExecuteNonQuery();
        }
    }
    public static bool CanCommentRepair(RepairRecord repair, string username, bool isAdmin)
    {
        return isAdmin || repair.CreatedBy == username || repair.AssignedTo == username;
    }

    public static bool TryAddRepairComment(int repairId, string username, bool isAdmin, string content)
    {
        if (string.IsNullOrWhiteSpace(content)) return false;
        var repair = GetRepairs().FirstOrDefault(r => r.Id == repairId);
        if (repair == null || !CanCommentRepair(repair, username, isAdmin)) return false;
        AddRepairComment(new RepairComment
        {
            RepairId = repairId,
            Author = username,
            Content = content.Trim()
        });
        return true;
    }

    public static void AddGroup(GroupRecord record)
    {
        EnsureCreated();
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO Groups (Name, Leader, MemberCount, District, CreatedAt) VALUES ($name, $leader, 1, $district, $created);";
        command.Parameters.AddWithValue("$name", record.Name);
        command.Parameters.AddWithValue("$leader", record.Leader);
        command.Parameters.AddWithValue("$district", record.District);
        command.Parameters.AddWithValue("$created", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        command.ExecuteNonQuery();
        command.CommandText = "INSERT INTO GroupMembers (GroupId, Name, Role, JoinedAt) VALUES (last_insert_rowid(), $leader, '負責人', date('now', 'localtime'));";
        command.ExecuteNonQuery();
    }

    public static void DeleteGroup(int id)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Groups WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }
    public static List<AttachmentRecord> GetAttachments(string caseId)
    {
        EnsureCreated();
        var list = new List<AttachmentRecord>();
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, CaseId, FileName, StoredName, UploadedAt FROM Attachments WHERE CaseId = $caseId ORDER BY Id DESC;";
        command.Parameters.AddWithValue("$caseId", caseId);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new AttachmentRecord
            {
                Id = reader.GetInt32(0),
                CaseId = reader.GetString(1),
                FileName = reader.GetString(2),
                StoredName = reader.GetString(3),
                UploadedAt = reader.GetString(4)
            });
        }
        return list;
    }

    public static void AddAttachment(AttachmentRecord record)
    {
        EnsureCreated();
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO Attachments (CaseId, FileName, StoredName, UploadedAt) VALUES ($caseId, $fileName, $storedName, $uploaded);";
        command.Parameters.AddWithValue("$caseId", record.CaseId);
        command.Parameters.AddWithValue("$fileName", record.FileName);
        command.Parameters.AddWithValue("$storedName", record.StoredName);
        command.Parameters.AddWithValue("$uploaded", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        command.ExecuteNonQuery();
    }
    public static void DeleteAttachment(int id)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Attachments WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }
    public static GroupRecord? GetGroupById(int id)
    {
        EnsureCreated();
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Name, Leader, MemberCount, District, CreatedAt FROM Groups WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", id);
        using var reader = command.ExecuteReader();
        if (!reader.Read()) return null;
        return new GroupRecord
        {
            Id = reader.GetInt32(0),
            Name = reader.GetString(1),
            Leader = reader.GetString(2),
            MemberCount = reader.GetInt32(3),
            District = reader.GetString(4),
            CreatedAt = reader.GetString(5)
        };
    }

    public static List<MemberRecord> GetMembers(int groupId)
    {
        EnsureCreated();
        var list = new List<MemberRecord>();
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, GroupId, Name, Role, JoinedAt FROM GroupMembers WHERE GroupId = $groupId ORDER BY Id;";
        command.Parameters.AddWithValue("$groupId", groupId);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new MemberRecord
            {
                Id = reader.GetInt32(0),
                GroupId = reader.GetInt32(1),
                Name = reader.GetString(2),
                Role = reader.GetString(3),
                JoinedAt = reader.GetString(4)
            });
        }
        return list;
    }

    public static void AddMember(MemberRecord record)
    {
        EnsureCreated();
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO GroupMembers (GroupId, Name, Role, JoinedAt) VALUES ($groupId, $name, $role, $joined);";
        command.Parameters.AddWithValue("$groupId", record.GroupId);
        command.Parameters.AddWithValue("$name", record.Name);
        command.Parameters.AddWithValue("$role", record.Role);
        command.Parameters.AddWithValue("$joined", DateTime.Now.ToString("yyyy-MM-dd"));
        command.ExecuteNonQuery();
        command.CommandText = "UPDATE Groups SET MemberCount = (SELECT COUNT(*) FROM GroupMembers WHERE GroupId = $groupId) WHERE Id = $groupId;";
        command.ExecuteNonQuery();
    }

    public static void DeleteMember(int id, int groupId)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM GroupMembers WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
        command.CommandText = "UPDATE Groups SET MemberCount = (SELECT COUNT(*) FROM GroupMembers WHERE GroupId = $groupId) WHERE Id = $groupId;";
        command.Parameters.AddWithValue("$groupId", groupId);
        command.ExecuteNonQuery();
    }
    public static string HashPassword(string password)
    {
        var bytes = System.Text.Encoding.UTF8.GetBytes("FakeSocialSalt:" + password);
        var hash = System.Security.Cryptography.SHA256.HashData(bytes);
        return Convert.ToHexString(hash);
    }

    public static string? ValidateUser(string username, string password)
    {
        EnsureCreated();
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Role FROM Users WHERE Username = $username AND PasswordHash = $hash;";
        command.Parameters.AddWithValue("$username", username);
        command.Parameters.AddWithValue("$hash", HashPassword(password));
        var role = command.ExecuteScalar() as string;
        return role;
    }
    public static List<(string Username, string Role)> GetUsers()
    {
        EnsureCreated();
        var list = new List<(string, string)>();
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Username, Role FROM Users ORDER BY Username;";
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            list.Add((reader.GetString(0), reader.GetString(1)));
        }
        return list;
    }

    public static bool AddUser(string username, string password, string role)
    {
        EnsureCreated();
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "INSERT OR IGNORE INTO Users (Username, PasswordHash, Role) VALUES ($username, $hash, $role);";
        command.Parameters.AddWithValue("$username", username);
        command.Parameters.AddWithValue("$hash", HashPassword(password));
        command.Parameters.AddWithValue("$role", role);
        return command.ExecuteNonQuery() > 0;
    }

    public static void ChangePassword(string username, string newPassword)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE Users SET PasswordHash = $hash WHERE Username = $username;";
        command.Parameters.AddWithValue("$hash", HashPassword(newPassword));
        command.Parameters.AddWithValue("$username", username);
        command.ExecuteNonQuery();
    }

    public static DateTime? GetLockedUntil(string username)
    {
        EnsureCreated();
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT LockedUntil FROM Users WHERE Username = $username;";
        command.Parameters.AddWithValue("$username", username);
        var value = command.ExecuteScalar() as string;
        if (string.IsNullOrEmpty(value)) return null;
        return DateTime.TryParse(value, out var until) ? until : null;
    }

    public static void RegisterLoginFailure(string username)
    {
        EnsureCreated();
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE Users SET FailedCount = FailedCount + 1 WHERE Username = $username;";
        command.Parameters.AddWithValue("$username", username);
        command.ExecuteNonQuery();

        command.CommandText = "SELECT FailedCount FROM Users WHERE Username = $username;";
        var count = Convert.ToInt32(command.ExecuteScalar() ?? 0);
        if (count >= 5)
        {
            command.CommandText = "UPDATE Users SET LockedUntil = $until, FailedCount = 0 WHERE Username = $username;";
            command.Parameters.AddWithValue("$until", DateTime.Now.AddMinutes(10).ToString("yyyy-MM-dd HH:mm:ss"));
            command.ExecuteNonQuery();
        }
    }

    public static void ResetLoginFailures(string username)
    {
        EnsureCreated();
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE Users SET FailedCount = 0, LockedUntil = '' WHERE Username = $username;";
        command.Parameters.AddWithValue("$username", username);
        command.ExecuteNonQuery();
    }
    public static void DeleteUser(string username)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Users WHERE Username = $username;";
        command.Parameters.AddWithValue("$username", username);
        command.ExecuteNonQuery();
    }
    public static AttachmentRecord? GetAttachmentById(int id)
    {
        EnsureCreated();
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, CaseId, FileName, StoredName, UploadedAt FROM Attachments WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", id);
        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            return new AttachmentRecord
            {
                Id = reader.GetInt32(0),
                CaseId = reader.GetString(1),
                FileName = reader.GetString(2),
                StoredName = reader.GetString(3),
                UploadedAt = reader.GetString(4)
            };
        }
        return null;
    }
}
