import axios from "axios";

const api = axios.create({baseURL: "http://localhost:5186"});

export default api; //En js no hay using