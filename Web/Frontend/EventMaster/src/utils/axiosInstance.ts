import axios from "axios";

export const axiosInstance = axios.create({
  baseURL: "https://localhost:7204", // Replace with your API base URL
  timeout: 5000,
  headers: { "Content-Type": "application/json" },
  withCredentials: true,
});

const getAccessToken = async () => {
  try {
    const res = await axios.post(
      "https://localhost:7204/api/auth/refresh-token",
      {},
      {
        withCredentials: true,
      },
    );
    console.log(res?.data?.accessToken || "HIBA!");
    return res?.data?.accessToken;
  } catch (error) {
    console.error("Failed to refresh token", error);
    return null;
  }
};

axiosInstance.interceptors.request.use(
  async function (config) {
    const token = await getAccessToken();
    if (token) {
      config.headers["Authorization"] = `Bearer ${token}`;
    }
    return config;
  },
  function (error) {
    return Promise.reject(error);
  },
);
