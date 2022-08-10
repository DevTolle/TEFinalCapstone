<template>
  <div>
      <h1>Card</h1>
      <div class="card">
          <p>Question: {{this.card.question}}</p>
          <button v-on:click="displayAnswer">Show Answer</button>
          <p v-if="isShown">{{card.answer}}</p>
      </div>
  </div>
</template>

<script>
import CardService from '../services/CardService.js';

export default {
    name: 'card',
    data() {
        return {
            card: {
                cardId: 1,
                deckId: 1,
                question: '',
                answer: '',

            },
            isShown: false,
        }
    },
    created(){
        console.log('created')
        CardService.getCard(this.$route.params.id)
                .then(response => {
                    if (response.status == 200){
                        this.card = response.data; 
                        console.log(response.data.question);
                        return response.cardId;
                    }
                
                })

    },

    methods: {
        getCard(cardId){
            console.log(this.$route.params.id);
            cardId;
            CardService.getCard(this.$route.params.id)
                .then(response => {
                    if (response.status == 200){
                        this.card = response.data; 
                        console.log(response.data.question);
                        return response.cardId;
                    }
                
                })
        },
        displayAnswer(){
            this.isShown = true;
        },

    }

}
</script>

<style>

.card{
    background-color: rgb(233, 224, 224);
    padding: 10rem;
}

</style>