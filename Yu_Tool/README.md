# 密碼雜湊函式檔 
* bin/Debug/passwordHash.dll
* bin/Release/passwordHash.dll
## 類別名稱
`` passwordHash`` 
## 類別方法名稱
```C# 
public Dictionary<string, byte[]> getSaltHash(string password)
```
* 輸入：原始密碼(字串)<br>
* 輸出：字典 [ key:"salt" 回傳 salt(byte[])、key:"hash" 回傳 hash(byte[])] ，共兩筆資料<br>
* eg.   

``` C#
passwordHash createHash = new passwordHash();
Dictionary<string, byte[]> result = createHash.getSaltHash("原始密碼");
byte[] mysalt = result["salt"];  // 須存入資料庫
byte[] myhash = result["hash"];  // 須存入資料庫
```
