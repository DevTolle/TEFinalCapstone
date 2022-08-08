import axios from 'axios';

export default {
    getCard(){
        console.log('Click me is working!')
        
        return axios.get(`card/1`);
    }
}
