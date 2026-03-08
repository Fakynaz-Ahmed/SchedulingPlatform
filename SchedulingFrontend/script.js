const API_URL = "https://localhost:57907/api";

async function login() {
  try {
    const email = document.getElementById("email").value;
    const password = document.getElementById("password").value;
    const response = await fetch(`${API_URL}/Authentication/login`, {
      method: "POST",
      headers: {
        "Content-Type": "application/json"
      },
      body: JSON.stringify({
        email,
        password
      })
    });
    const data = await response.json();
    if (data.success) {
      localStorage.setItem("token", data.data.token);
      window.location = "services.html";
    } else {
      document.getElementById("msg").innerText = "Login failed";
    }
  }
  catch (error) {
    console.error(error);
  }
}
async function register() {
  try {
    const email = document.getElementById("email").value;
    const password = document.getElementById("password").value;
    const fullName = document.getElementById("name").value;
    const role = document.getElementById("role").value;
    const response = await fetch(`${API_URL}/Authentication/register`, {
      method: "POST",
      headers: {
        "Content-Type": "application/json"
      },
      body: JSON.stringify({
        email,
        password,
        fullName,
        role
      })
    });
    const data = await response.json();
    console.log(data);
    if (response.ok && data.success) {
      alert("registered successfully");
      window.location = "login.html";
    } else {
      alert(data.message || "Registration failed");
    }
  } catch (error) {
    console.error(error);
    alert("Cannot connect to server");
  }

}


function getUserRole() {
  const token = localStorage.getItem("token");
  if (!token) return null;
  const payload = JSON.parse(atob(token.split('.')[1]));
  return payload["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"];
}
function getCurrentUserId() {
  const token = localStorage.getItem("token");
  if (!token) return null;
  const payload = JSON.parse(atob(token.split('.')[1]));
  return parseInt(payload["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"]);
}
function showProviderPanel() {
  const role = getUserRole();
  const panel = document.getElementById("providerPanel");
  if (role === "Provider") {
    panel.style.display = "block";
  } else {
    panel.style.display = "none";
  }
}


async function loadServices() {
  const search = document.getElementById("search").value;
  const container = document.getElementById("services");
  container.innerHTML = "";
  try {
    const response = await fetch(`${API_URL}/Service?nameToSearch=${encodeURIComponent(search)}`);
    if (!response.ok) {
      console.error("Failed to fetch services:", response.status, response.statusText);
      container.innerHTML = `<p>Error loading services</p>`;
      return;
    }
    const data = await response.json();
    if (!data.data || data.data.length === 0) {
      container.innerHTML = "<p>No services found</p>";
      return;
    }
    const role = getUserRole();
    data.data.forEach((s) => {
      console.log(s)
      container.innerHTML += `
            <div class="card">
                <h3>${s.name}</h3>
                <p>${s.description}</p>
                <p>${s.durationMinutes}</p>
                <p>Price: ${s.price}</p>
                <button onclick="goBooking(${s.id})">Book</button>
            </div>
            `;
    });
  } catch (error) {
    console.error("Error loading services:", error);
    container.innerHTML = "<p>Cannot connect to server</p>";
  }
}
async function createService() {
  let token = localStorage.getItem("token");
  if (!token) {
    alert("You are not logged in!");
    return;
  }
  token = token.replace(/^"(.*)"$/, '$1');
  const name = document.getElementById("name").value;
  const description = document.getElementById("description").value;
  const durationMinutes = document.getElementById("duration").value;
  const price = document.getElementById("price").value;
  try {
    const response = await fetch(`${API_URL}/Service`, {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
        "Authorization": `Bearer ${token}`
      },
      body: JSON.stringify({
        name: name,
        description: description,
        durationMinutes: parseInt(durationMinutes),
        price: parseFloat(price)
      })
    });

    if (!response.ok) {
      console.error("Failed request:", response.status, response.statusText);
      alert(`Error: ${response.status} - ${response.statusText}`);
      return;
    }

    const data = await response.json();

    if (data.success) {
      alert("Service created");
      loadServices();
      closeCreateService();
    } else {
      alert("Failed to create service");
    }
  } catch (error) {
    console.error("Network or JSON error:", error);
    alert("Cannot connect to server");
  }
}
function openCreateService() {
  document.getElementById("createServiceForm").style.display = "block";
}
function closeCreateService() {
  document.getElementById("createServiceForm").style.display = "none";
}


async function createAvailability() {

  const token = localStorage.getItem("token");
  if (!token) {
    alert("You are not logged in!");
    return;
  }
  const startTime = document.getElementById("start").value;
  const endTime = document.getElementById("end").value;
  try {
    const response = await fetch(`${API_URL}/Availability`, {

      method: "POST",

      headers: {
        "Content-Type": "application/json",
        "Authorization": `Bearer ${token}`
      },

      body: JSON.stringify({
        startTime,
        endTime
      })

    });

    const data = await response.json();

    if (data.success) {

      alert("Availability slot created");
    }
    closeCreateAvailability()

  }
  catch (error) {
    console.error("Network or JSON error:", error);
    alert("Cannot connect to server");
  }

}
function openCreateAvailability() {
  document.getElementById("createAvailabilityForm").style.display = "block";
}
function closeCreateAvailability() {
  document.getElementById("createAvailabilityForm").style.display = "none";
}


function goBooking(id) {
  console.log("Storing serviceId:", id);
  localStorage.setItem("serviceId", id);
  window.location = "booking.html";
}
async function createBooking() {
  const token = localStorage.getItem("token");
  if (!token) {
    alert("You are not logged in!");
    return;
  }
  const serviceId = parseInt(localStorage.getItem("serviceId"));
  const timeValue = document.getElementById("time").value;
  if (!timeValue) {
    alert("Please select a time");
    return;
  }
  const startTime = new Date(timeValue).toISOString();
  try {
    const response = await fetch(`${API_URL}/Booking`, {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
        "Authorization": `Bearer ${token}`
      },
      body: JSON.stringify({
        serviceId,
        startTime
      })
    });
    const data = await response.json();
    if (data.success) {
      alert("Booking created");
      window.location = "mybookings.html";
    }
  }
  catch (error) {
    console.error(error);
  }
}
async function loadBookings() {
  const currentUserId = getCurrentUserId();
  const token = localStorage.getItem("token");
  try {
    const response = await fetch(`${API_URL}/Booking/my`, {
      headers: {
        "Authorization": `Bearer ${token}`
      }
    });
    const data = await response.json();
    const container = document.getElementById("bookings");
    container.innerHTML = "";
    data.data.forEach(b => {
      const showCancel = b.customerId === currentUserId;
      container.innerHTML += `
    <div class="card">
      <p>${b.serviceName}</p>
      <p>${b.startTime}</p>
      <p>${b.status}</p>
      ${showCancel ? `<button onclick="cancelBooking(${b.id})">Cancel</button>` : ""}
    </div>`;
    });
  }
  catch (error) {
    console.error(error);
  }
}
async function cancelBooking(id) {
  const token = localStorage.getItem("token");
  await fetch(`${API_URL}/Booking/${id}/cancel`, {
    method: "PUT",
    headers: {
      "Authorization": `Bearer ${token}`
    }
  });
  loadBookings();
}