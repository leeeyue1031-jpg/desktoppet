using System;
using System.Collections.Generic;

namespace DesktopPet.Core
{
    [Serializable] public class VisitRecord { public string id, friendId, message; public long utc; }
    public class FriendSnapshot { public string id, name; public int level; public bool online; }
    public interface IFriendService
    {
        IReadOnlyList<FriendSnapshot> ListFriends();
        bool LeaveVisit(string friendId, string requestId, long utc);
        IReadOnlyList<VisitRecord> History { get; }
    }
    // 本地模拟边界；未来服务端负责身份、去重、时间与同步，不把模拟结果伪装成联网。
    public sealed class LocalFriendService : IFriendService
    {
        readonly PetData data;
        readonly FriendSnapshot[] friends = {
            new FriendSnapshot { id = "demo-mochi", name = "Mochi", level = 7, online = false },
            new FriendSnapshot { id = "demo-luna", name = "Luna", level = 12, online = false }
        };
        public LocalFriendService(PetData data) { this.data = data; }
        public IReadOnlyList<FriendSnapshot> ListFriends() => friends;
        public IReadOnlyList<VisitRecord> History => data.visits;
        public bool LeaveVisit(string friendId, string requestId, long utc)
        {
            if (string.IsNullOrEmpty(requestId) || Array.Find(friends, f => f.id == friendId) == null) return false;
            if (data.visits.Exists(v => v.id == requestId)) return false;
            data.visits.Add(new VisitRecord { id = requestId, friendId = friendId, utc = utc, message = "Your pets shared a quiet picnic. Saved locally for the next visit." });
            if (data.visits.Count > 50) data.visits.RemoveAt(0);
            return true;
        }
    }
}
