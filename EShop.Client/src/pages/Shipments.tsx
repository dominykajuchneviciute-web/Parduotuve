import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import { useAuth } from "../AuthContext";
import type { DeliveryMethod, ShipmentResponse, ShipmentStatus } from "../types";
import {
    cancelShipment,
    getMyShipments,
    markAsShipped,
} from "../services/shipmentService";

const methodLabels: Record<DeliveryMethod, string> = {
    ParcelLocker: "Paštomatas",
    Courier: "Kurjeris",
    PostOffice: "Pašto skyrius",
};

const statusConfig: Record<ShipmentStatus, { label: string; badge: string }> = {
    Created: { label: "Paruošta siuntimui", badge: "bg-warning text-dark" },
    Shipped: { label: "Išsiųsta", badge: "bg-primary" },
    Delivered: { label: "Pristatyta", badge: "bg-success" },
    Cancelled: { label: "Atšaukta", badge: "bg-secondary" },
};

export default function Shipments() {
    const { user, loading: authLoading } = useAuth();
    const navigate = useNavigate();

    const [shipments, setShipments] = useState<ShipmentResponse[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const [success, setSuccess] = useState<string | null>(null);
    const [trackingInputs, setTrackingInputs] = useState<Record<number, string>>({});
    const [busyId, setBusyId] = useState<number | null>(null);

    async function loadShipments() {
        setLoading(true);
        setError(null);
        try {
            const data = await getMyShipments();
            setShipments(data);
        } catch (err) {
            setError(err instanceof Error ? err.message : "Nepavyko gauti siuntų.");
        } finally {
            setLoading(false);
        }
    }

    useEffect(() => {
        if (authLoading) return;
        if (!user) {
            navigate("/login");
            return;
        }
        void loadShipments();
    }, [authLoading, user, navigate]);

    async function handleShip(id: number) {
        setBusyId(id);
        setError(null);
        setSuccess(null);
        try {
            await markAsShipped(id, trackingInputs[id]);
            setSuccess("Siunta pažymėta kaip išsiųsta!");
            await loadShipments();
        } catch (err) {
            setError(err instanceof Error ? err.message : "Nepavyko išsiųsti siuntos.");
        } finally {
            setBusyId(null);
        }
    }

    async function handleCancel(id: number) {
        if (!window.confirm("Ar tikrai norite atšaukti šią siuntą?")) return;
        setBusyId(id);
        setError(null);
        setSuccess(null);
        try {
            await cancelShipment(id);
            setSuccess("Siunta atšaukta.");
            await loadShipments();
        } catch (err) {
            setError(err instanceof Error ? err.message : "Nepavyko atšaukti siuntos.");
        } finally {
            setBusyId(null);
        }
    }

    if (authLoading || loading) {
        return <div className="container mt-4">Kraunamos siuntos...</div>;
    }

    const outgoing = shipments.filter((s) => s.senderId === user?.id);
    const incoming = shipments.filter((s) => s.receiverId === user?.id);

    const renderCard = (s: ShipmentResponse, isOutgoing: boolean) => {
        const st = statusConfig[s.status];
        return (
            <div key={s.id} className="card mb-3 shadow-sm">
                <div className="card-body">
                    <div className="d-flex justify-content-between align-items-start flex-wrap gap-2 mb-2">
                        <div>
                            <h5 className="card-title mb-1">
                                {s.itemName ?? `Prekė #${s.itemId}`}
                            </h5>
                            <span className={`badge ${st.badge}`}>{st.label}</span>
                        </div>
                        <small className="text-muted">
                            Sukurta: {new Date(s.createdAt).toLocaleString()}
                        </small>
                    </div>

                    <div className="small mb-2">
                        <div>
                            <strong>Būdas:</strong> {methodLabels[s.method]}
                        </div>
                        <div>
                            <strong>Gavėjas:</strong> {s.recipientName} ({s.phoneNumber})
                        </div>
                        <div>
                            <strong>Adresas / paštomatas:</strong> {s.destination}
                        </div>
                        {s.trackingCode && (
                            <div className="mt-1">
                                <strong>Siuntos sekimo kodas:</strong>{" "}
                                <span className="badge bg-info text-dark">{s.trackingCode}</span>
                            </div>
                        )}
                        {s.shippedAt && (
                            <div className="text-muted">
                                Išsiųsta: {new Date(s.shippedAt).toLocaleString()}
                            </div>
                        )}
                    </div>

                    {isOutgoing && s.status === "Created" && (
                        <div className="border-top pt-3 mt-2 d-flex flex-wrap gap-2 align-items-center">
                            <input
                                type="text"
                                className="form-control form-control-sm"
                                style={{ maxWidth: "240px" }}
                                placeholder="Sekimo kodas (nebūtina)"
                                value={trackingInputs[s.id] ?? ""}
                                onChange={(e) =>
                                    setTrackingInputs((prev) => ({
                                        ...prev,
                                        [s.id]: e.target.value,
                                    }))
                                }
                            />
                            <button
                                type="button"
                                className="btn btn-primary btn-sm"
                                disabled={busyId === s.id}
                                onClick={() => void handleShip(s.id)}
                            >
                                Pažymėti kaip išsiųstą
                            </button>
                            <button
                                type="button"
                                className="btn btn-outline-danger btn-sm"
                                disabled={busyId === s.id}
                                onClick={() => void handleCancel(s.id)}
                            >
                                Atšaukti siuntą
                            </button>
                        </div>
                    )}
                </div>
            </div>
        );
    };

    return (
        <div className="container mt-4">
            <h2 className="mb-4">Mano siuntos</h2>

            {error && <div className="alert alert-danger">{error}</div>}
            {success && <div className="alert alert-success">{success}</div>}

            <div className="row">
                <div className="col-md-6 mb-4">
                    <h4 className="mb-3">Išsiųstos / siunčiamos ({outgoing.length})</h4>
                    {outgoing.length === 0 ? (
                        <p className="text-muted">Išsiųstų siuntų dar nėra.</p>
                    ) : (
                        outgoing.map((s) => renderCard(s, true))
                    )}
                </div>

                <div className="col-md-6 mb-4">
                    <h4 className="mb-3">Gaunamos siuntos ({incoming.length})</h4>
                    {incoming.length === 0 ? (
                        <p className="text-muted">Gaunamų siuntų dar nėra.</p>
                    ) : (
                        incoming.map((s) => renderCard(s, false))
                    )}
                </div>
            </div>
        </div>
    );
}