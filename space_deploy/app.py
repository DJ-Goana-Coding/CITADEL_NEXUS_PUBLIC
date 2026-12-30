import os
from http.server import BaseHTTPRequestHandler, HTTPServer


class HealthHandler(BaseHTTPRequestHandler):
    def do_GET(self):
        self.send_response(200)
        self.send_header("Content-Type", "text/plain")
        self.end_headers()
        model_id = os.environ.get("MODEL_REPO_ID", "unset")
        msg = f"Hybrid-Swarm-v1 Bridge Online | MODEL_REPO_ID={model_id}\n"
        self.wfile.write(msg.encode("utf-8"))


if __name__ == "__main__":
    host = os.environ.get("HOST", "127.0.0.1")
    port = int(os.environ.get("PORT", "7860"))
    server = HTTPServer((host, port), HealthHandler)
    print(f"Listening on {host}:{port}...")
    server.serve_forever()
