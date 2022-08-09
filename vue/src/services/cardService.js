import axios from 'axios';

export default {
    getCard(id){
        console.log('Click me is working!')
        
        return axios.get(`card/${id}`);
    }
}
