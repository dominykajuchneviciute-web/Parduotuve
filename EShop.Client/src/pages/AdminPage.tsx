
import { useEffect, useState } from "react";
import { useAuth } from "../AuthContext";
import { useNavigate } from "react-router-dom";

const API = "http://localhost:5145/api";

type AdminUser = {
    id: string;
    userName: string | null;
    email: string | null;
    roles: string[];
    isBlocked: boolean;
};

export default function AdminPage() {
    const { user, loading } = useAuth();
    const navigate = useNavigate();

    const [users, setUsers] = useState<AdminUser[]>([]);
    const [selectedRoles, setSelectedRoles] =
        useState<Record<string, string>>({});
    const [error, setError] = useState<string | null>(null);
    const [loadingUsers, setLoadingUsers] = useState(false);

    const isAdmin = user?.roles.includes("Admin") ?? false;

    async function loadUsers() {
        setLoadingUsers(true);
        setError(null);

        try {
            const response = await fetch(`${API}/admin/users`, {
                credentials: "include",
            });

            if (!response.ok) {
                setError("Nepavyko gauti naudotojų.");
                return;
            }

            const data: AdminUser[] = await response.json();
            setUsers(data);

            const roles: Record<string, string> = {};
            data.forEach((u) => {
                roles[u.id] = u.roles[0] ?? "";
            });
            setSelectedRoles(roles);
        } catch {
            setError("Nepavyko prisijungti prie serverio.");
        } finally {
            setLoadingUsers(false);
        }
    }

    useEffect(() => {
        if (loading) return;

        if (!isAdmin) {
            navigate("/");
            return;
        }

        void loadUsers();
    }, [loading, isAdmin, navigate]);

    async function changeRole(userId: string) {
        const newRole = selectedRoles[userId];

        if (!newRole) {
            setError("Pasirinkite rolę.");
            return;
        }

        try {
            const response = await fetch(
                `${API}/admin/users/${userId}/role`,
                {
                    method: "PUT",
                    headers: { "Content-Type": "application/json" },
                    credentials: "include",
                    body: JSON.stringify({ newRole }),
                }
            );

            if (!response.ok) {
                setError("Nepavyko pakeisti naudotojo rolės.");
                return;
            }

            await loadUsers();
        } catch {
            setError("Nepavyko prisijungti prie serverio.");
        }
    }

    async function toggleBlock(u: AdminUser) {
        const action = u.isBlocked ? "atblokuoti" : "užblokuoti";

        if (!window.confirm(
            `Ar tikrai norite ${action} naudotoją ${u.email}?`
        )) return;

        try {
            const endpoint = u.isBlocked ? "unblock" : "block";

            const response = await fetch(
                `${API}/admin/users/${u.id}/${endpoint}`,
                {
                    method: "POST",
                    credentials: "include",
                }
            );

            if (!response.ok) {
                setError(`Nepavyko ${action} naudotojo.`);
                return;
            }

            await loadUsers();
        } catch {
            setError("Nepavyko prisijungti prie serverio.");
        }
    }

    if (loading || !isAdmin) return null;

    return (
        <div className= "container" >
        <h2 className="mb-4" > Administratoriaus valdymas </h2>

    {
        error && (
            <div className="alert alert-warning" > { error } </div>
      )
    }

    <h3 className="mb-3" > Naudotojų valdymas </h3>

    { loadingUsers && <p>Kraunami naudotojai...</p> }

    {
        !loadingUsers && users.length === 0 && (
            <p className="text-muted" > Naudotojų nėra.</p>
      )
    }

    <div className="d-flex flex-column gap-3" >
    {
        users.map((u) => (
            <div className= "card" key = { u.id } >
            <div className="card-body" >
        <h5 className="card-title" >
        { u.email ?? u.userName }
        </h5>

        < p className = "mb-2" >
        Dabartinė rolė: { " "}
                {
                u.roles.length > 0
                    ? u.roles.join(", ")
                    : "Nėra rolės"
            }
            </p>

            <p>
                Būsena: { " "}
        < span className = {
            u.isBlocked
                ? "text-danger fw-bold"
                : "text-success fw-bold"
        } >
        { u.isBlocked ? "Užblokuotas" : "Aktyvus" }
        </span>
        </p>

        < div className = "d-flex flex-wrap gap-2" >
        <select
                  className="form-select w-auto"
                  value = { selectedRoles[u.id] ?? "" }
                  onChange = {(e) =>
            setSelectedRoles((previous) => ({
                ...previous,
                [u.id]: e.target.value,
            }))
                  }
        >
        <option value="" > Pasirinkite rolę </option>
            < option value = "User" > User </option>
                < option value = "Moderator" > Moderator </option>
                    < option value = "Admin" > Admin </option>
                        </select>

                        < button
    className = "btn btn-primary"
    disabled = {
                    !selectedRoles[u.id] ||
        selectedRoles[u.id] === (u.roles[0] ?? "")
}
onClick = {() => void changeRole(u.id)}
                >
    Keisti rolę
        </button>

        < button
className = {`btn ${u.isBlocked ? "btn-success" : "btn-danger"
    }`}
onClick = {() => void toggleBlock(u)}
                >
{ u.isBlocked ? "Atblokuoti" : "Užblokuoti" }
    </button>
    </div>
    </div>
    </div>
        ))}
</div>
    </div>
  );
}
