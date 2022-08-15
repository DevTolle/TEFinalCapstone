<template>
  <div>
      <p>Question: {{currentCard+1}}</p>
      <p>{{$store.state.DeckOfCards[currentCard].question}}</p>
      <!--<button v-on:click="previousCard()">Previous</button>
      <button v-on:click="nextCard()">Next</button>-->

      <button v-on:click="markCorrect()">Correct</button>
      <button v-on:click="markIncorrect()">Incorrect</button>

      <button v-on:click="completeSession()">Complete Session</button>
  </div>
</template>

<script>
export default {
    data(){
        return{
            currentCard: 0,

        };
    },
    methods: {
        nextCard() {
            if(this.currentCard < this.$store.state.DeckOfCards.length - 1){
                this.currentCard++;
            }
        },
        previousCard() {
            if(this.currentCard > 0){
                this.currentCard--;
            }
        },
        completeSession(){
            this.$router.push({name: 'result'})
        },
        markCorrect(){
            if(this.currentCard < this.$store.state.DeckOfCards.length - 1){
                this.currentCard++;
            }
            else {
                this.$router.push({name: 'result'});
            }
        },
        markIncorrect(){
            if(this.currentCard < this.$store.state.DeckOfCards.length - 1){
                this.currentCard++;
            }
            else {
                this.$router.push({name: 'result'});
            }
        }
    }
}
</script>

<style>

</style>