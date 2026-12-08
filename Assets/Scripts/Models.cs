using System;

// ponytail: field names = JSON keys (camelCase) để JsonUtility map khớp, khỏi attribute
[Serializable]
public class LoginRequest
{
    public string username;
    public string password;
}

[Serializable]
public class LoginResponse
{
    public string token;
    public string username;
    public string role;
}

[Serializable]
public class RegisterRequest
{
    public string username;
    public string password;
}

[Serializable]
public class AccountDto
{
    public int id;
    public string username;
    public string role;
    public string accountCode;
    public int balance;
    public string createdAt;
}

[Serializable]
public class ClassDto
{
    public int id;
    public string name;
    public int baseHp;
    public int baseAttack;
    public int baseDefense;
    public int hpPerLevel;
    public int attackPerLevel;
    public int defensePerLevel;
}

[Serializable]
public class CreateCharacterRequest
{
    public string name;
    public int classId;
}

[Serializable]
public class CharacterDto
{
    public int id;
    public string name;
    public int classId;
    public string className;
    public int level;
    public int hp;
    public int attack;
    public int defense;
    public int accountId;
}

[Serializable]
public class ErrorDto
{
    public string message;
}

// JsonUtility không parse mảng gốc -> mỗi list một wrapper cụ thể
[Serializable]
public class ClassList
{
    public ClassDto[] items;
}

[Serializable]
public class CharacterList
{
    public CharacterDto[] items;
}

public static class Json
{
    public static T[] Array<T>(string raw)
    {
        var wrapped = "{\"items\":" + (string.IsNullOrEmpty(raw) ? "[]" : raw) + "}";
        if (typeof(T) == typeof(ClassDto))
            return (T[])(object)UnityEngine.JsonUtility.FromJson<ClassList>(wrapped).items;
        if (typeof(T) == typeof(CharacterDto))
            return (T[])(object)UnityEngine.JsonUtility.FromJson<CharacterList>(wrapped).items;
        throw new NotSupportedException("No wrapper for " + typeof(T).Name);
    }
}
