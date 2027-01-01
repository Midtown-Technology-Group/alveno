// Copyright (c) 2026 Midtown Technology Group
// SPDX-License-Identifier: AGPL-3.0-only

using System.Text.Json;
using Bifrost.DeviceLifecycle;

namespace Bifrost.Bootstrap;

public static class Status
{
    public static void Write(Checkpoint checkpoint, Stream destination)
    {
        var session = checkpoint.SessionJson.Length == 0
            ? null
            : JsonSerializer.Deserialize(checkpoint.SessionJson, ProtocolJson.Default.Session);

        using var output = new Utf8JsonWriter(destination);
        output.WriteStartObject();
        output.WriteString("installation_id", checkpoint.InstallationId);
        output.WriteString("session_id", session?.SessionId);
        output.WriteString("pairing_code", session?.PairingCode);
        output.WriteString("state", session?.State ?? "not_registered");
        output.WriteString("last_outcome", checkpoint.LastOutcome);
        output.WriteString("last_seen_at", session?.LastSeenAt);
        output.WriteString("boot_id", checkpoint.BootId);
        output.WriteNumber("acknowledged_sequence", checkpoint.LastAcknowledgedSequence);
        output.WriteNumber("pending_events", checkpoint.PendingEvents.Count);
        output.WriteBoolean("software_key_fallback", checkpoint.KeyProvider == "Microsoft Software Key Storage Provider");
        output.WriteEndObject();
    }
}
